import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailUserDetachedModel } from '@app/declarations/models/task-detail-user-detached.model';
import { getUserTextRepresentation } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { first, map } from 'rxjs/operators';

@Component({
  selector: 'app-user-detached',
  templateUrl: './user-detached.component.html',
  styleUrls: ['../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserDetachedComponent implements OnInit, HistoryItemDataComponentInterface<TaskDetailUserDetachedModel> {
  @Input() public data: TaskDetailUserDetachedModel;

  public oldPerformer$: Observable<UserShortModel>;
  public oldPerformerDisplayName$: Observable<string>;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(private readonly store: Store) {}

  public ngOnInit(): void {
    this.oldPerformer$ = this.users$.pipe(
      first(),
      map(users => users.find(user => user.id === this.data.oldPerformerId))
    );

    this.oldPerformerDisplayName$ = this.oldPerformer$.pipe(map(user => getUserTextRepresentation(user)));
  }
}
