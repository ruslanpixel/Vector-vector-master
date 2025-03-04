import { ChangeDetectionStrategy, Component, TemplateRef, ViewEncapsulation } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';

@Component({
  selector: 'app-data-grid-template-renderer',
  templateUrl: './data-grid-template-renderer.component.html',
  styleUrls: ['./data-grid-template-renderer.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DataGridTemplateRendererComponent implements ICellRendererAngularComp {
  public template: TemplateRef<HTMLElement>;
  public templateContext: { $implicit: unknown; params: ICellRendererParams };

  public refresh(params: ICellRendererParams): boolean {
    this.templateContext = {
      $implicit: params.data,
      params
    };
    return true;
  }

  public agInit(params: ICellRendererParams): void {
    this.template = params['templateRef'];
    this.refresh(params);
  }
}
