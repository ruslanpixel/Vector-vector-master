import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { Duration } from '@app/declarations';
import { differenceInCalendarDays } from 'date-fns';

@Component({
  selector: 'app-duration',
  templateUrl: './duration.component.html',
  styleUrls: ['./duration.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DurationComponent {
  @Input() public duration: Duration;
  @Input() public showDays: boolean = false;
  @Input() public fontSize: number = 12;

  public get daysCount(): number {
    return differenceInCalendarDays(this.duration.end, this.duration.start) + 1;
  }

  public get dayWordForm(): string {
    if (this.daysCount >= 11 && this.daysCount <= 19) {
      return 'дней';
    }
    const lastNumber: number = this.daysCount % 10;
    switch (lastNumber) {
      case 1:
        return `день`;
      case 2:
      case 3:
      case 4:
        return `дня`;
      default:
        return `дней`;
    }
  }
}
