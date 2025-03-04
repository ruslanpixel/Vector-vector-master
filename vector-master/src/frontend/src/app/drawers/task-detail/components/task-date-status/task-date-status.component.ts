import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Input,
  OnChanges,
  SimpleChange,
  SimpleChanges,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { VOID } from '@app/constants/void.const';
import { AcceptStatus } from '@app/declarations';
import { SelectableItem } from '@app/declarations/classes/abstract';
import { filterTruthy, isNullOrUndefined } from '@app/functions';
import { TaskDetailDatesActions } from '@app/stores';
import { DroppableComponent } from '@meistersoft/pupakit';
import { Store } from '@ngxs/store';
import { isSameDay } from 'date-fns';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { take } from 'rxjs/operators';

import { TaskDetailDatesMultiselectionService } from '../../services/task-detail-dates-multiselection.service';

@Component({
  selector: 'app-task-date-status',
  templateUrl: './task-date-status.component.html',
  styleUrls: ['./task-date-status.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskDateStatusComponent extends SelectableItem<Date> implements AfterViewInit, OnChanges {
  @ViewChild(DroppableComponent) public droppable: DroppableComponent;
  public readonly acceptStatus: typeof AcceptStatus = AcceptStatus;

  @Input() public status: AcceptStatus;
  @Input() public date: Date;

  @Input() public canChangeStatus: boolean;

  public readonly canChange$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  constructor(
    protected readonly taskDetailDatesMultiselectionService: TaskDetailDatesMultiselectionService,
    protected readonly elementRef: ElementRef<HTMLElement>,
    private readonly store: Store
  ) {
    super(taskDetailDatesMultiselectionService, elementRef);
  }

  protected select(): void {
    this.canChange$
      .pipe(take(1), filterTruthy())
      .subscribe(() => this.taskDetailDatesMultiselectionService.select(this.date));
  }

  protected selectionCompleteHandler(range: Date[]): void {
    if (!isSameDay(range[range.length - 1], this.date)) {
      return;
    }
    this.droppable.open();
  }

  public ngOnChanges(changes: SimpleChanges): void {
    const canChangeStatus: SimpleChange = changes.canChangeStatus;
    if (!isNullOrUndefined(canChangeStatus)) {
      this.canChange$.next(canChangeStatus.currentValue);
    }
  }
  public ngAfterViewInit(): void {
    this.droppable.beforeClose = () => this.beforeDroppableCloseHandler();
  }

  public isDateSelected(): Observable<boolean> {
    return this.taskDetailDatesMultiselectionService.isSelected(this.date);
  }

  public selectHandler(status: AcceptStatus): void {
    this.taskDetailDatesMultiselectionService.range$.pipe(take(1)).subscribe((selectedDates: Date[]) => {
      this.store.dispatch(new TaskDetailDatesActions.SetDaysStatus(selectedDates, status));
      this.droppable.close();
    });
  }

  private beforeDroppableCloseHandler(): Observable<void> {
    this.taskDetailDatesMultiselectionService.clearSelected();
    return of(VOID);
  }
}
