import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { UserShortModel } from '@app/declarations';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailUserAttachedModel } from '@app/declarations/models/task-detail-user-attached.model';
import { getUserTextRepresentation } from '@app/functions';
import { UsersState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { first, map } from 'rxjs/operators';

@Component({
  selector: 'app-user-attached',
  templateUrl: './user-attached.component.html',
  styleUrls: ['../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class UserAttachedComponent implements OnInit, HistoryItemDataComponentInterface<TaskDetailUserAttachedModel> {
  @Input() public data: TaskDetailUserAttachedModel;

  public newPerformer$: Observable<UserShortModel>;
  public newPerformerDisplayName$: Observable<string>;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(private readonly store: Store) {}

  public ngOnInit(): void {
    this.newPerformer$ = this.users$.pipe(
      first(),
      map(users => users.find(user => user.id === this.data.newPerformerId))
    );

    this.newPerformerDisplayName$ = this.newPerformer$.pipe(map(user => getUserTextRepresentation(user)));
  }
}
