import { Component } from '@angular/core';
import { WorkingGroupDataService } from '@app/services/working-group-data.service';

import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-expand-cell',
  templateUrl: './expand-cell.component.html',
  styleUrls: ['./expand-cell.component.scss']
})
export class ExpandCellComponent extends BaseCellComponent<boolean> {
  constructor(private readonly workingGroupDataService: WorkingGroupDataService) {
    super();
  }
  public expandRow(): void {
    this.workingGroupDataService.expandMark(this.rowData.id);
  }
}
