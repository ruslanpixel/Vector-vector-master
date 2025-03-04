export const isNonEmptyArray: <T>(array: T[]) => boolean = <T>(array: T[]): boolean => {
  return Array.isArray(array) && !Object.is(array.length, 0);
};
