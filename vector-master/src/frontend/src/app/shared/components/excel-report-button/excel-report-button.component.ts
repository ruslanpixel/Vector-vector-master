import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';

@Component({
  selector: 'app-excel-report-button',
  templateUrl: './excel-report-button.component.html',
  styleUrls: ['./excel-report-button.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ExcelReportButtonComponent {}
