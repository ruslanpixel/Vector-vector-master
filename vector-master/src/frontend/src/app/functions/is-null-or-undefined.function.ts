export const isNullOrUndefined: <T>(entity: T) => boolean = <T>(entity: T): boolean => {
  return entity === undefined || entity === null;
};
