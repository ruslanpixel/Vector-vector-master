import { Component } from '@angular/core';
import { TaskStatus } from '@app/declarations/enums/task-status.enum';
import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-status-cell',
  templateUrl: './status-cell.component.html',
  styleUrls: ['./status-cell.component.scss']
})
export class StatusCellComponent extends BaseCellComponent<TaskStatus> {}
