import { Component, HostListener, Input } from '@angular/core';

import { ChecklistStorageService } from '../../services/checklist-storage.service';

@Component({
  selector: 'app-action-cell',
  templateUrl: './action-cell.component.html',
  styleUrls: ['./action-cell.component.scss']
})
export class ActionCellComponent {
  @Input() public itemId: string;
  constructor(private readonly checklistStorageService: ChecklistStorageService) {}

  @HostListener('click')
  public delete(): void {
    this.checklistStorageService.deleteItem(this.itemId);
  }
}
