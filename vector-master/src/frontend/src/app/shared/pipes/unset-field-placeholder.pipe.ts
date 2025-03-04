import { Pipe, PipeTransform } from '@angular/core';
import { isNil } from 'lodash';

@Pipe({
  name: 'unsetFieldPlaceholder'
})
export class UnsetFieldPlaceholderPipe implements PipeTransform {
  public transform(value: string, placeholder: string = 'Не указан'): string {
    return isNil(value) || value === '' ? placeholder : value;
  }
}
