export const isEmptyString: (value: string) => boolean = (value: string): boolean => {
  return typeof value === 'string' && Object.is(value.length, 0);
};
