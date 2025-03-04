import { DOCUMENT } from '@angular/common';
import { Component, Inject, Input, OnChanges } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';
import { AlertService } from '@app/services';

enum Type {
  SharedFolder,
  URL,
  Text
}

interface DisplayElement {
  type: Type;
  value: string;
}

@Component({
  selector: 'app-description',
  templateUrl: './description.component.html',
  styleUrls: ['./description.component.scss']
})
export class DescriptionComponent implements OnChanges {
  public Type: any = Type;
  public elements: DisplayElement[] = [];

  @Input()
  public value: string | null = '';
  private static readonly sharedNetworkFolderRegexp: RegExp = new RegExp(/^([a-zA-Z]:|\\)\\[\\\S|*\S]?.*$/);
  private static readonly uriRegexp: RegExp = new RegExp(/\w+:(\/?\/?)[^\s]+/);

  constructor(@Inject(DOCUMENT) private readonly document: Document, private readonly alert: AlertService) {}

  public ngOnChanges(): void {
    this.applyFormatting();
  }

  public clipboardAction(str: string): void {
    this.copyToClipboard(str);
    this.alert.info('Ссылка была скопирована в буфер обмена');
  }

  private applyFormatting(): void {
    this.elements = [];

    const parts: string[] = (isNullOrUndefined(this.value) ? '' : this.value).split(/(\s|\n)/);
    for (const part of parts) {
      let elementType: Type = Type.Text;

      if (DescriptionComponent.sharedNetworkFolderRegexp.test(part)) {
        elementType = Type.SharedFolder;
      } else if (DescriptionComponent.uriRegexp.test(part)) {
        elementType = Type.URL;
      }

      this.elements.push(
        {
          type: elementType,
          value: part
        },
        {
          type: Type.Text,
          value: ' '
        }
      );
    }
  }

  private copyToClipboard(value: string): void {
    this.document.addEventListener('copy', (event: ClipboardEvent) => {
      event.clipboardData.setData('text/plain', value);
      event.preventDefault();
      this.document.removeEventListener('copy', null);
    });
    this.document.execCommand('copy');
  }
}
