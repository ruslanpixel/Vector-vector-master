export function excludeUndefinedFromArray<T>(array: T[]): T[] {
  return array.filter((innerValue: T) => {
    return !Object.is(innerValue, undefined);
  });
}
