import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { FormatTranslationKeyPipe } from '@app/shared/pipes';
import { TranslatePipe } from '@ngx-translate/core';

/** @deprecated */
@Component({
  selector: 'app-task-status-old',
  templateUrl: './task-status-old.component.html',
  styleUrls: ['./task-status-old.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [TranslatePipe, FormatTranslationKeyPipe]
})
export class TaskStatusOldComponent {
  @Input() public status: TaskStatus = TaskStatus.New;
}
