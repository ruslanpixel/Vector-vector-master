import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { ExCalendarDayModel } from '@app/declarations';

@Component({
  selector: 'app-work-schedule-element',
  templateUrl: './work-schedule-element.component.html',
  styleUrls: ['./work-schedule-element.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class WorkScheduleElementComponent {
  @Input() public specialDate: ExCalendarDayModel;
  @Input() public date: Date | undefined;
  @Input() public isWeekend: boolean;
}
