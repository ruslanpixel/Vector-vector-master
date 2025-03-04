import { ChangeDetectionStrategy, Component, Input, OnChanges } from '@angular/core';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { BehaviorSubject } from 'rxjs';

@Component({
  selector: 'app-skeleton-cell',
  templateUrl: './skeleton-cell.component.html',
  styleUrls: ['./skeleton-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SkeletonCellComponent implements OnChanges {
  public isLoading$: BehaviorSubject<boolean> = new BehaviorSubject(true);

  @Input()
  public value: string | null = null;

  public ngOnChanges(): void {
    if (!isNullOrUndefined(this.value)) {
      this.isLoading$.next(false);
    }
  }
}
