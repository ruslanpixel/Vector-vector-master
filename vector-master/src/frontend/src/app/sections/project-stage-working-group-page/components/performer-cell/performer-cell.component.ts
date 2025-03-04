import { Component } from '@angular/core';
import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-performer-cell',
  templateUrl: './performer-cell.component.html',
  styleUrls: ['./performer-cell.component.scss']
})
export class PerformerCellComponent extends BaseCellComponent<string> {}
