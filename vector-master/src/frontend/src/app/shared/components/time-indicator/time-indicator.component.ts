import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';

@Component({
  selector: 'app-time-indicator',
  templateUrl: './time-indicator.component.html',
  styleUrls: ['./time-indicator.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TimeIndicatorComponent {
  @Input() public minutes: number = 0;
  @Input() public maxMinutes: number = 0;

  public get indicatorClassName(): string {
    if (this.minutes === 0 || this.minutes < this.maxMinutes) {
      return 'free';
    }
    if (this.minutes === this.maxMinutes) {
      return 'normal';
    }
    return 'over';
  }

  public get plannedTimePercentage(): number {
    return TimeIndicatorComponent.getPercentage(this.minutes, this.maxMinutes);
  }

  private static getPercentage(value: number, absoluteValue: number): number {
    const percentage: number = (value * 100) / absoluteValue;
    return percentage > 100 ? 100 : percentage;
  }
}
