import { Directive, ElementRef, HostListener, Input, OnChanges, Renderer2 } from '@angular/core';
import { ComponentChange, ComponentChanges, ReportService } from '@app/declarations';
import { isNullOrUndefined, tapError } from '@app/functions';
import { AlertService } from '@app/services';

@Directive({
  selector: '[appDownloadReport]'
})
export class DownloadReportDirective implements OnChanges {
  private readonly linkElement: HTMLLinkElement;

  @Input() public downloadReportService: ReportService = null;

  @Input() public disabled: boolean = false;

  constructor(
    private readonly alertService: AlertService,
    private readonly renderer: Renderer2,
    private readonly elementRef: ElementRef
  ) {
    this.linkElement = this.renderer.createElement('a');
  }

  public ngOnChanges(changes: ComponentChanges<this>): void {
    if (isNullOrUndefined(changes)) {
      return;
    }
    this.toggleDisabledStyles(changes.disabled);
  }

  @HostListener('click')
  public download(): void {
    this.downloadReportService
      .getFile()
      .pipe(tapError(() => this.alertService.error('Не удалось скачать файл')))
      .subscribe((file: File) => this.downloadFile(file));
  }

  public downloadFile(file: File): void {
    const link: any = this.linkElement;
    link.href = URL.createObjectURL(file);
    link.download = file.name;
    link.click();
  }

  private toggleDisabledStyles(change: ComponentChange<this, boolean>): void {
    if (isNullOrUndefined(change)) {
      return;
    }
    const disabled: boolean = change.currentValue;
    if (disabled) {
      this.renderer.setStyle(this.elementRef.nativeElement, 'cursor', 'default');
      this.renderer.setStyle(this.elementRef.nativeElement, 'pointer-events', 'none');
    }
    if (!disabled) {
      this.renderer.removeStyle(this.elementRef.nativeElement, 'cursor');
      this.renderer.removeStyle(this.elementRef.nativeElement, 'pointer-events');
    }
  }
}
