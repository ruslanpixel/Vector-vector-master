import { formatDate } from '@angular/common';
import { Inject, LOCALE_ID, Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'formattedDate'
})
export class FormattedDatePipe implements PipeTransform {
  constructor(@Inject(LOCALE_ID) private readonly locale: string) {}

  public transform(value: Date | string, format: string = 'dd.LL.yy'): string {
    if (typeof value === 'string') {
      return formatDate(value.split('T')[0], format, this.locale);
    }
    return formatDate(value, format, this.locale);
  }
}
