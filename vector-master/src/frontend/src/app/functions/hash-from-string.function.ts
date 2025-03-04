// tslint:disable:no-bitwise
export function hashFromString(value: string): number {
  return new Array(value.length)
    .fill(0)
    .reduce(
      (previousValue: number, _: number, currentIndex: number) =>
        value.charCodeAt(currentIndex) + ((previousValue << 5) - previousValue)
    ) as number;
}
