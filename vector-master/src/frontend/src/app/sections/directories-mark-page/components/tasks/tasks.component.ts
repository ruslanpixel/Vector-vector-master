import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { ComponentType } from '@angular/cdk/portal';
import { Component, OnDestroy } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TemplateTask } from '@app/declarations';
import { DeleteConfirmComponent } from '@app/dialogs';
import { AddTemplateTaskComponent } from '@app/dialogs/add-template-task/add-template-task.component';
import { ExcelFileLoader, LoadFromExcelComponent } from '@app/dialogs/load-from-excel/load-from-excel.component';
import { distinctUntilSerializedChanged } from '@app/functions';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { AlertService } from '@app/services';
import { MarksRequestsService } from '@app/services/requests/marks-requests.service';
import { TemplateTasksRequestsService } from '@app/services/requests/template-tasks-requests.service';
import { CurrentMarkActions, CurrentMarkState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, merge, Observable, Subject, zip } from 'rxjs';
import { multiScan } from 'rxjs-multi-scan';
import { catchError, filter, first, map, shareReplay, switchMap, takeUntil, tap, withLatestFrom } from 'rxjs/operators';

import { SelectedMarkService } from '../../services/selected-mark.service';

interface EditorTemplateTask extends TemplateTask {
  isInteractive: boolean;
}

interface EditEvent {
  id: string;
  newValue: Partial<EditorTemplateTask>;
}

interface SwapEvent {
  fromIndex: number;
  toIndex: number;
}

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.component.html',
  styleUrls: ['./tasks.component.scss']
})
export class TasksComponent implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  private readonly refresh$: Observable<EditorTemplateTask[]>;
  private readonly add$: Subject<EditorTemplateTask> = new Subject();
  private readonly edit$: Subject<EditEvent> = new Subject();
  private readonly remove$: Subject<string> = new Subject();
  private readonly swapElements$: Subject<SwapEvent> = new Subject();
  private readonly updateList$: Subject<EditorTemplateTask[]> = new Subject();

  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);
  public readonly data$: Observable<EditorTemplateTask[]>;
  public readonly empty$: Observable<boolean>;

  constructor(
    public readonly selectedMarkService: SelectedMarkService,
    private readonly dialog: MatDialog,
    private readonly alertService: AlertService,
    private readonly marksRequestsService: MarksRequestsService,
    private readonly templateTasksRequestsService: TemplateTasksRequestsService,
    private readonly store: Store
  ) {
    const templateTasksOrder$: Observable<string[]> = this.store.select(CurrentMarkState.getTemplateTasksOrder());
    const templateTasks$: Observable<TemplateTask[]> = this.store.select(CurrentMarkState.getTemplateTasks());

    this.refresh$ = zip(templateTasksOrder$, templateTasks$).pipe(
      takeUntil(this.unsubscribe$),
      /** @todo change type */
      map(([order, backendTasks]: [string[] | null, TemplateTask[]]): EditorTemplateTask[] => {
        const mappedValues: {
          isInteractive: boolean;
          id: string;
          markId: string;
          name: string;
          completionPercentage: number;
          manHours: number;
        }[] = backendTasks.map((task: TemplateTask) => ({
          ...task,
          isInteractive: true
        }));

        if (
          order === null ||
          order.length !== backendTasks.length ||
          !mappedValues.every(value => order.includes(value.id))
        ) {
          return mappedValues;
        }

        const sortedValues: EditorTemplateTask[] = new Array<EditorTemplateTask>(mappedValues.length);
        for (const value of mappedValues) {
          const index: number = order.findIndex(itemIdInOrder => itemIdInOrder === value.id);
          sortedValues[index] = value;
        }

        return sortedValues;
      }),
      tap(() => this.isLoading$.next(false))
    );

    this.data$ = multiScan(
      this.refresh$,
      (_, value) => value,
      this.add$,
      (storage, value) => this.addReducer(storage, value),
      this.edit$,
      (storage, value) => this.editReducer(storage, value),
      this.swapElements$,
      (storage, value) => this.swapReducer(storage, value),
      this.remove$,
      (storage, value) => this.removeReducer(storage, value),
      this.updateList$,
      (_, value) => this.updateListReducer(value),
      []
    ).pipe(takeUntil(this.unsubscribe$), shareReplay(1));

    this.empty$ = this.data$.pipe(map(data => data.length === 0));

    const dataOrder$: Observable<string[]> = this.data$.pipe(map(dataArray => dataArray.map(item => item.id)));

    dataOrder$
      .pipe(
        distinctUntilSerializedChanged(),
        withLatestFrom(this.selectedMarkService.selectedItemId$, this.selectedMarkService.canEditTemplateTasks$),
        filter(([_order, _selectedItemId, canEdit]: [string[], string, boolean]) => canEdit),
        switchMap(([order, selectedItemId]: [string[], string, boolean]) =>
          this.marksRequestsService.putTemplateTasksOrder(selectedItemId, order)
        ),
        takeUntil(this.unsubscribe$)
      )
      .subscribe();

    merge(this.add$, this.edit$, this.remove$)
      .pipe(
        takeUntil(this.unsubscribe$),
        switchMap(() => this.data$.pipe(first())),
        map(list => list.reduce((accumulator, item) => accumulator + item.completionPercentage, 0)),
        filter(total => Math.floor(total) !== 100)
      )
      .subscribe({
        next: (): void => this.alertService.warning('Сумма процентов по комплекту должна равняться 100')
      });

    this.data$
      .pipe(
        distinctUntilSerializedChanged(),
        withLatestFrom(this.selectedMarkService.selectedItemId$),
        takeUntil(this.unsubscribe$)
      )
      .subscribe(([templateTasks, selectedItemId]: [EditorTemplateTask[], string]) => {
        const ids: string[] = templateTasks.map((templateTask: EditorTemplateTask) => templateTask.id);
        this.store.dispatch(
          new CurrentMarkActions.Update(selectedItemId, {
            templateTasks,
            templateTasksOrder: ids
          })
        );
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public addTemplateTask(): void {
    const action: Observable<unknown> = this.dialog
      .open(AddTemplateTaskComponent)
      .afterClosed()
      .pipe(
        notNil(),
        withLatestFrom(this.selectedMarkService.selectedItemId$),
        switchMap(([frontendModel, selectedItemId]) => {
          const model: TemplateTask = {
            ...frontendModel,
            markId: selectedItemId
          };

          const fakeId: string = Guid.create().toString();
          this.add$.next({
            ...model,
            id: fakeId,
            isInteractive: false
          });

          return this.templateTasksRequestsService.post(model).pipe(
            tap(backendModel => {
              this.edit$.next({
                id: fakeId,
                newValue: {
                  ...backendModel,
                  isInteractive: true
                }
              });
            }),
            catchError(error => {
              this.remove$.next(fakeId);
              return error;
            })
          );
        })
      );

    action.subscribe({
      error: (): void => this.alertService.error('Не удалось добавить задачу')
    });
  }

  public addTemplateTasksFromFile(): void {
    this.selectedMarkService.selectedItemId$
      .pipe(first())
      .pipe(
        switchMap(selectedItemId => {
          const loader: ExcelFileLoader<TemplateTask[]> = (file: File): Observable<TemplateTask[]> => {
            return this.marksRequestsService.postTemplateTasksFromFile(selectedItemId, file);
          };
          const dialog: ComponentType<LoadFromExcelComponent<TemplateTask[]>> = LoadFromExcelComponent;
          const afterClose: Observable<TemplateTask[]> = this.dialog.open(dialog, { data: loader }).afterClosed();
          return afterClose.pipe(notNil());
        })
      )
      .subscribe(templateTasks => {
        const editorTemplateTasks: EditorTemplateTask[] = templateTasks.map(templateTask => {
          return {
            ...templateTask,
            isInteractive: true
          };
        });
        this.updateList$.next(editorTemplateTasks);
      });
  }

  public editTemplateTask(task: EditorTemplateTask): void {
    const action: Observable<unknown> = this.dialog
      .open(AddTemplateTaskComponent, { data: task })
      .afterClosed()
      .pipe(
        notNil(),
        switchMap(frontendModel => {
          this.edit$.next({
            id: task.id,
            newValue: {
              ...frontendModel
            }
          });

          return this.templateTasksRequestsService.put(frontendModel.id, frontendModel).pipe(
            catchError(error => {
              this.edit$.next({
                id: task.id,
                newValue: {
                  ...task
                }
              });

              return error;
            })
          );
        })
      );

    action.subscribe({
      error: (): void => this.alertService.error('Не удалось изменить задачу')
    });
  }

  public deleteTemplateTask(task: EditorTemplateTask): void {
    const action: Observable<unknown> = this.dialog
      .open(DeleteConfirmComponent)
      .afterClosed()
      .pipe(
        filter(result => result === true),
        switchMap(() => {
          this.remove$.next(task.id);

          return this.templateTasksRequestsService.delete(task.id).pipe(
            catchError(error => {
              this.add$.next(task);
              return error;
            })
          );
        })
      );

    action.subscribe({
      error: (): void => this.alertService.error('Не удалось удалить задачу')
    });
  }

  public listSorted(some: CdkDragDrop<any>): void {
    this.swapElements$.next({
      fromIndex: some.previousIndex,
      toIndex: some.currentIndex
    });
  }

  public addReducer(storage: EditorTemplateTask[], value: EditorTemplateTask): EditorTemplateTask[] {
    storage = [...storage, value];
    this.selectedMarkService.updateTemplateTasksCount(storage.length);
    return storage;
  }

  public editReducer(storage: EditorTemplateTask[], value: EditEvent): EditorTemplateTask[] {
    storage = storage.map(item => {
      return item.id === value.id
        ? {
            ...item,
            ...value.newValue
          }
        : item;
    });
    return storage;
  }

  public swapReducer(storage: EditorTemplateTask[], value: SwapEvent): EditorTemplateTask[] {
    const tmp: EditorTemplateTask = storage[value.fromIndex];
    storage[value.fromIndex] = storage[value.toIndex];
    storage[value.toIndex] = tmp;

    return storage;
  }

  public removeReducer(storage: EditorTemplateTask[], value: string): EditorTemplateTask[] {
    storage = storage.filter(item => item.id !== value);
    this.selectedMarkService.updateTemplateTasksCount(storage.length);
    return storage;
  }

  public updateListReducer(value: EditorTemplateTask[]): EditorTemplateTask[] {
    this.selectedMarkService.updateTemplateTasksCount(value.length);
    return value;
  }
}
