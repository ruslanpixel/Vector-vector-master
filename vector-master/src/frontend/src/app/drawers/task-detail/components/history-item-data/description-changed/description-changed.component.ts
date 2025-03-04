import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { HistoryItemDataComponentInterface } from '@app/declarations/interfaces/history-item-data-component.interface';
import { TaskDetailDescriptionChangedModel } from '@app/declarations/models/task-detail-description-changed.model';

@Component({
  selector: 'app-description-changed',
  templateUrl: './description-changed.component.html',
  styleUrls: ['../task-detail-history-data.components.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DescriptionChangedComponent
  implements HistoryItemDataComponentInterface<TaskDetailDescriptionChangedModel> {
  @Input() public data: TaskDetailDescriptionChangedModel;
}
