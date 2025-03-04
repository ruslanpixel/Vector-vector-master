import { Pipe, PipeTransform } from '@angular/core';
import { isNull } from '@app/functions';

@Pipe({
  name: 'entityFilter'
})
export class EntityFilterPipe implements PipeTransform {
  public transform<T>(array: T[], filterByProperty: string, targetValue: string): T[] {
    if (isNull(array) || isNull(filterByProperty) || isNull(targetValue) || targetValue === '') {
      return array;
    }
    return array.filter(innerElement =>
      (innerElement[filterByProperty] as string).toString().toLowerCase().includes(targetValue.toLowerCase())
    );
  }
}
