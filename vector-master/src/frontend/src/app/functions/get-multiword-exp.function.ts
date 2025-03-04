import { regexpSpecialCharsEscape } from './regexp-special-chars-escape.function';

export function getMultiwordExp(value: string): string {
  return `^(?=.*${regexpSpecialCharsEscape(value).split(' ').join(')(?=.*')}).*$`;
}
