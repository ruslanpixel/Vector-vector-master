import { ChangeDetectionStrategy, Component, OnDestroy, ViewEncapsulation } from '@angular/core';
import { CurrentMarkActions } from '@app/stores';
import { Store } from '@ngxs/store';

import { SelectedMarkService } from './services/selected-mark.service';

@Component({
  selector: 'app-directories-mark-page',
  templateUrl: './directories-mark-page.component.html',
  styleUrls: ['./directories-mark-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [SelectedMarkService]
})
export class DirectoriesMarkPageComponent implements OnDestroy {
  constructor(private readonly store: Store) {}

  public ngOnDestroy(): void {
    this.store.dispatch(new CurrentMarkActions.Clear());
  }
}
