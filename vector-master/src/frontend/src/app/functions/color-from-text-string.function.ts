import { colorFromHash } from '@app/functions/color-from-hash.function';
import { hashFromString } from '@app/functions/hash-from-string.function';

export function colorFromTextString(value: string): string {
  const hash: number = hashFromString(value);
  return colorFromHash(hash);
}
