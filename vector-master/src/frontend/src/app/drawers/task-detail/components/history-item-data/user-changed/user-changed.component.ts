import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailUserChangedModel } from '@app/declarations/models/task-detail-user-changed.model';
import { getUserTextRepresentation } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { first, map } from 'rxjs/operators';

@Component({
  selector: 'app-user-changed',
  templateUrl: './user-changed.component.html',
  styleUrls: ['../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserChangedComponent implements OnInit, HistoryItemDataComponentInterface<TaskDetailUserChangedModel> {
  @Input() public data: TaskDetailUserChangedModel;
  public newPerformer$: Observable<UserShortModel>;
  public newPerformerDisplayName$: Observable<string>;
  public oldPerformer$: Observable<UserShortModel>;
  public oldPerformerDisplayName$: Observable<string>;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(private readonly store: Store) {}

  public ngOnInit(): void {
    this.newPerformer$ = this.users$.pipe(
      first(),
      map(users => users.find(user => user.id === this.data.newPerformerId))
    );

    this.newPerformerDisplayName$ = this.newPerformer$.pipe(map(user => getUserTextRepresentation(user)));

    this.oldPerformer$ = this.users$.pipe(
      first(),
      map(users => users.find(user => user.id === this.data.oldPerformerId))
    );

    this.oldPerformerDisplayName$ = this.oldPerformer$.pipe(map(user => getUserTextRepresentation(user)));
  }
}
