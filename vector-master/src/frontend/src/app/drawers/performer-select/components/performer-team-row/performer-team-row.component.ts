import { AsyncPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { PerformerTeamModel } from '@app/declarations/models/performer-team.model';
import { TaskPerformerModel } from '@app/declarations/models/task-performer.model';
import { TaskDetailActions } from '@app/stores';
import { Store } from '@ngxs/store';

@Component({
  selector: 'app-performer-team-row',
  templateUrl: './performer-team-row.component.html',
  styleUrls: ['./performer-team-row.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class PerformerTeamRowComponent {
  @Input()
  public team: PerformerTeamModel;

  @Output()
  public close: EventEmitter<void> = new EventEmitter<void>();
  public isExpanded: boolean = true;
  constructor(private readonly store: Store) {}
  public expansionToggle(): void {
    this.isExpanded = !this.isExpanded;
  }
  public setPerformer(userId: string, teamId: string): void {
    const newPerformer: TaskPerformerModel = { userId, teamId, userTaskId: undefined };
    this.store.dispatch(new TaskDetailActions.SetPerformer(newPerformer));
    this.close.emit();
  }
}
