import { Directive, HostListener, Input } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';

@Directive({
  selector: '[appOpenFileInViewer]'
})
export class OpenFileInViewerDirective {
  @Input()
  public appOpenFileInViewer: DocumentInfoModel;

  @HostListener('click')
  public open(): void {
    window.open(`/document/${this.appOpenFileInViewer.id}`, '_blank');
  }
}
