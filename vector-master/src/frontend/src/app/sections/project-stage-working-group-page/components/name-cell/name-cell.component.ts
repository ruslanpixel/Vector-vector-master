import { Component } from '@angular/core';
import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-name-cell',
  templateUrl: './name-cell.component.html',
  styleUrls: ['./name-cell.component.scss']
})
export class NameCellComponent extends BaseCellComponent<string> {}
