import { Pipe, PipeTransform } from '@angular/core';
import { getFormattedTranslationKey } from '@app/functions';

@Pipe({
  name: 'formatTranslationKey',
  pure: false
})
export class FormatTranslationKeyPipe implements PipeTransform {
  public transform(rawKey: string): string {
    return getFormattedTranslationKey(rawKey);
  }
}
