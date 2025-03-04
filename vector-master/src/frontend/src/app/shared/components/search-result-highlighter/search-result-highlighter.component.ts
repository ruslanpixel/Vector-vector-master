import { Component, ElementRef, Input, OnChanges, Renderer2 } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';
import { toString } from 'lodash';

@Component({
  selector: 'app-search-result-highlighter',
  template: '',
  styleUrls: ['./search-result-highlighter.component.scss']
})
export class SearchResultHighlighterComponent implements OnChanges {
  @Input()
  public filter: string = null;

  @Input()
  public value: string | null = '';

  constructor(private readonly host: ElementRef, private readonly renderer: Renderer2) {}

  public ngOnChanges(): void {
    if (isNullOrUndefined(this.filter)) {
      return;
    }
    const sanitizedValue: string = toString(this.value);
    this.filter = this.filter.trim().replace(new RegExp('\\s', 'g'), '|');

    const result: string =
      this.filter === ''
        ? sanitizedValue
        : sanitizedValue.replace(new RegExp(this.filter, 'giu'), '<span style="background: yellow">$&</span>');
    this.renderer.setProperty(this.host.nativeElement, 'innerHTML', result);
  }
}
