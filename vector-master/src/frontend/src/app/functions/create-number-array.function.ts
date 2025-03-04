export function createNumberArray(maxValue: number): number[] {
  return [...Array(maxValue + 1).keys()];
}
