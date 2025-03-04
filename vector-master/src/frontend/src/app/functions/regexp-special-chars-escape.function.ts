export function regexpSpecialCharsEscape(value: string): string {
  const specials: string[] = ['/', '.', '*', '+', '?', '|', '(', ')', '[', ']', '{', '}', '\\'];
  const specialsRegExp: RegExp = new RegExp(`(\\${specials.join('|\\')})`, 'gim');
  return value.replace(new RegExp(specialsRegExp, 'gi'), '\\$1');
}
