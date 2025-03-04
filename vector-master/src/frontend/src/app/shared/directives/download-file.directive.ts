import { HttpErrorResponse } from '@angular/common/http';
import { Directive, HostListener, Input, Renderer2 } from '@angular/core';
import { DocumentInfoModel } from '@app/declarations';
import { AlertService, DocumentsRequestsService } from '@app/services';
import { environment } from '@environment';

@Directive({
  selector: '[appDownloadFile]'
})
export class DownloadFileDirective {
  protected baseUrl: string = `${environment.apiPrefix}/documents`;
  private readonly linkElement: HTMLLinkElement;

  @Input() public appDownloadFile: DocumentInfoModel = null;

  constructor(
    private readonly renderer: Renderer2,
    private readonly _documentsRequestsService: DocumentsRequestsService,
    private readonly _alertService: AlertService
  ) {
    this.linkElement = this.renderer.createElement('a');
  }

  @HostListener('click')
  public download(): void {
    this._documentsRequestsService.getBlobFile(this.appDownloadFile.id).subscribe(
      response => {
        this.downloadFile(response, response.type);
      },
      (error: HttpErrorResponse) => {
        this._alertService.error(error.message, error.status);
      }
    );
  }

  public downloadFile(data: Blob, type: string): void {
    const link: any = this.linkElement;
    const blob: Blob = new Blob([data], { type });
    link.href = URL.createObjectURL(blob);
    link.download = this.appDownloadFile.name;
    link.click();
  }
}
