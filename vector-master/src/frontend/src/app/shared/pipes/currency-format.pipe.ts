import { Pipe, PipeTransform } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';

@Pipe({
  name: 'currencyFormat'
})
export class CurrencyFormatPipe implements PipeTransform {
  public transform(value: number, currency?: string): string {
    const stringValue: string = value.toString();

    const split: string[] = stringValue.split('.');
    const integerPart: string = split[0];
    const fraction: string = split[1];

    const result: string[] = new Array<string>();
    for (let i: number = 1; i <= integerPart.length; i++) {
      result.push(integerPart[integerPart.length - i]);

      const isLast: boolean = i !== integerPart.length;
      if (i % 3 === 0 && isLast) {
        result.push(' ');
      }
    }

    let returnValue: string = result.reverse().join('');
    if (!isNullOrUndefined(fraction)) {
      returnValue = `${returnValue}.${fraction}`;
    }
    if (!isNullOrUndefined(currency)) {
      returnValue += ' ' + currency;
    }

    return returnValue;
  }
}
