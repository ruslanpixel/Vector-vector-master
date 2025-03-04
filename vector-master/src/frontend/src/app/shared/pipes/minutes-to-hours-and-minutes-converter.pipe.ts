import { Pipe, PipeTransform } from '@angular/core';
import { MinutesToHoursFormat } from '@app/declarations';
import { minutesToHoursAndMinutes } from '@app/functions/minutes-to-hours-and-minutes-converter.function';

@Pipe({
  name: 'minutesToHours'
})
export class MinutesToHoursAndMinutesConverterPipe implements PipeTransform {
  public transform(value: number, format: MinutesToHoursFormat = 'delimiter'): string {
    return minutesToHoursAndMinutes(value, format);
  }
}
