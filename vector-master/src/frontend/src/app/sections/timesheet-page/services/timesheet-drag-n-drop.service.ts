import { DOCUMENT } from '@angular/common';
import { Inject, Injectable, OnDestroy, Renderer2 } from '@angular/core';
import { TASK_STATUSES_FLOW } from '@app/constants';
import { CurrentDraggableTaskCard, TaskStatus } from '@app/declarations';
import { ModalsService } from '@app/features/modal/services/modals.service';
import { filterNotNil, isNullOrUndefined } from '@app/functions';
import { TaskStatusMessageModalComponent } from '@app/modals';
import { TaskCardsActions } from '@app/stores';
import { Store } from '@ngxs/store';
import { BehaviorSubject, combineLatest, forkJoin, Observable, of, Subscription } from 'rxjs';
import { filter, map, pairwise, shareReplay, switchMap, take } from 'rxjs/operators';

const DRAGGABLE_CLONE_OFFSET_PX: number = 10;

@Injectable()
export class TimesheetDragNDropService implements OnDestroy {
  public readonly currentDraggableTaskCard$: BehaviorSubject<CurrentDraggableTaskCard> = new BehaviorSubject(null);
  public readonly currentDraggableTaskCardClone$: BehaviorSubject<HTMLElement> = new BehaviorSubject<HTMLElement>(null);
  public readonly clonePosition$: BehaviorSubject<[number, number]> = new BehaviorSubject(null);
  public readonly newTaskStatus$: BehaviorSubject<TaskStatus> = new BehaviorSubject(null);

  public readonly draggingAction$: Observable<
    [HTMLElement, [number, number], CurrentDraggableTaskCard]
  > = combineLatest([this.currentDraggableTaskCardClone$, this.clonePosition$, this.currentDraggableTaskCard$]).pipe(
    filter(
      ([currentDraggableTaskCardClone, clonePosition]: [HTMLElement, [number, number], CurrentDraggableTaskCard]) =>
        !isNullOrUndefined(currentDraggableTaskCardClone) && !isNullOrUndefined(clonePosition)
    )
  );

  public readonly isDragging$: Observable<boolean> = this.currentDraggableTaskCard$.pipe(
    map((currentDraggableListItem: CurrentDraggableTaskCard) => !isNullOrUndefined(currentDraggableListItem))
  );

  public readonly availableTaskStatuses$: Observable<TaskStatus[]> = this.currentDraggableTaskCard$.pipe(
    map((taskCard: CurrentDraggableTaskCard) => {
      if (isNullOrUndefined(taskCard)) {
        return [];
      }
      const currentStatus: TaskStatus = taskCard.task.status;
      return TASK_STATUSES_FLOW.get(currentStatus);
    }),
    shareReplay(1)
  );

  public readonly lastUsedUserTaskId$: BehaviorSubject<string> = new BehaviorSubject(null);

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly renderer: Renderer2,
    @Inject(DOCUMENT) private readonly document: Document,
    private readonly store: Store,
    private readonly modalsService: ModalsService
  ) {
    this.subscription.add(this.handleDraggingAction()).add(this.handleCurrentDraggableTaskCardCloneChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public dragStart(taskCard: CurrentDraggableTaskCard): void {
    this.cloneTaskCardElement(taskCard.element);
    this.setCurrentDraggableTaskCard(taskCard);
  }

  public drop(): void {
    forkJoin([this.currentDraggableTaskCard$.pipe(take(1), filterNotNil()), this.newTaskStatus$.pipe(take(1))])
      .pipe(
        filter(([taskCard, newStatus]: [CurrentDraggableTaskCard, TaskStatus]) => {
          const availableTaskStatuses: TaskStatus[] = TASK_STATUSES_FLOW.get(taskCard.task.status);
          const isValid: boolean =
            !isNullOrUndefined(taskCard) && !isNullOrUndefined(newStatus) && availableTaskStatuses.includes(newStatus);
          if (!isValid) {
            this.clearCurrentDraggableListItemData();
            this.lastUsedUserTaskId$.next(taskCard.task.userTaskId);
          }
          return isValid;
        }),
        switchMap(([taskCard, newStatus]: [CurrentDraggableTaskCard, TaskStatus]) => {
          if (newStatus !== TaskStatus.Paused) {
            return forkJoin([of(''), of(taskCard), of(newStatus)]);
          }

          const modalResult$: Observable<string> = this.modalsService.open<
            TaskStatusMessageModalComponent,
            null,
            string
          >(TaskStatusMessageModalComponent, {
            hasBackdrop: true,
            closeOnBackdropClick: true,
            data: null
          });
          return forkJoin([modalResult$, of(taskCard), of(newStatus)]);
        })
      )
      .subscribe(([message, taskCard, newStatus]: [string, CurrentDraggableTaskCard, TaskStatus]) => {
        this.clearCurrentDraggableListItemData();
        this.lastUsedUserTaskId$.next(taskCard.task.userTaskId);

        if (isNullOrUndefined(message)) {
          return;
        }

        this.store.dispatch(
          new TaskCardsActions.ChangeCardStatus(taskCard.task.userTaskId, taskCard.task.status, newStatus, message)
        );
      });
  }

  private setCurrentDraggableTaskCard(draggableTaskCard: CurrentDraggableTaskCard): void {
    this.currentDraggableTaskCard$.next(draggableTaskCard);
  }

  private cloneTaskCardElement(element: HTMLElement): void {
    const clone: HTMLElement = element.cloneNode(true) as HTMLElement;
    this.renderer.addClass(clone, 'clone');
    this.currentDraggableTaskCardClone$.next(clone);
  }

  private clearCurrentDraggableListItemData(): void {
    this.currentDraggableTaskCardClone$.next(null);
    this.currentDraggableTaskCard$.next(null);
    this.newTaskStatus$.next(null);
  }

  private handleDraggingAction(): Subscription {
    return this.draggingAction$.subscribe(
      ([currentDraggableTaskCardClone, [positionX, positionY]]: [
        HTMLElement,
        [number, number],
        CurrentDraggableTaskCard
      ]) => {
        this.renderer.setStyle(currentDraggableTaskCardClone, 'top', `${positionY + DRAGGABLE_CLONE_OFFSET_PX}px`);
        this.renderer.setStyle(currentDraggableTaskCardClone, 'left', `${positionX + DRAGGABLE_CLONE_OFFSET_PX}px`);
      }
    );
  }

  private handleCurrentDraggableTaskCardCloneChanges(): Subscription {
    return this.currentDraggableTaskCardClone$
      .pipe(
        pairwise(),
        filter(
          ([oldElement, newElement]: [HTMLElement, HTMLElement]) =>
            !isNullOrUndefined(oldElement) || !isNullOrUndefined(newElement)
        )
      )
      .subscribe(([oldElement, newElement]: [HTMLElement, HTMLElement]) => {
        if (isNullOrUndefined(newElement)) {
          this.renderer.removeChild(this.document.body, oldElement);
          return;
        }
        this.renderer.appendChild(this.document.body, newElement);
      });
  }
}
