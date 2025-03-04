import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Input,
  OnDestroy,
  ViewChild,
  ViewEncapsulation
} from '@angular/core';
import { TaskStatus } from '@app/declarations';
import { filterNotNil } from '@app/functions';
import { BehaviorSubject, Observable, Subscription } from 'rxjs';
import { map } from 'rxjs/operators';

import { TimesheetDragNDropService } from '../../services/timesheet-drag-n-drop.service';

@Component({
  selector: 'app-column-placeholder',
  templateUrl: './column-placeholder.component.html',
  styleUrls: ['./column-placeholder.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ColumnPlaceholderComponent implements AfterViewInit, OnDestroy {
  @ViewChild('placeholder') public placeholderRef: ElementRef<HTMLElement>;

  @Input() public taskStatus: TaskStatus;

  private readonly draggableCardPosition$: Observable<[number, number]> = this.timesheetDragNDropService.clonePosition$;
  public readonly isAvailalbe$: Observable<boolean> = this.timesheetDragNDropService.availableTaskStatuses$.pipe(
    map((availableStatuses: TaskStatus[]) => availableStatuses.includes(this.taskStatus))
  );

  public readonly isActive$: BehaviorSubject<boolean> = new BehaviorSubject(false);

  private readonly subscription: Subscription = new Subscription();

  constructor(private readonly timesheetDragNDropService: TimesheetDragNDropService) {}

  public ngAfterViewInit(): void {
    this.subscription.add(this.handleDraggableCardPositionChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  private handleDraggableCardPositionChanges(): Subscription {
    return this.draggableCardPosition$.pipe(filterNotNil()).subscribe(([x, y]: [number, number]) => {
      const clientRect: ClientRect = this.placeholderRef.nativeElement.getBoundingClientRect();
      const mouseInPlaceholder: boolean =
        clientRect.left <= x &&
        clientRect.left + clientRect.width >= x &&
        clientRect.top <= y &&
        clientRect.top + clientRect.height >= y;
      this.isActive$.next(mouseInPlaceholder);
      if (mouseInPlaceholder) {
        this.timesheetDragNDropService.newTaskStatus$.next(this.taskStatus);
      }
    });
  }
}
