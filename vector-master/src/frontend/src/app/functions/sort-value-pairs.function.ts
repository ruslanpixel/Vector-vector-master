import { ValuePair } from '@app/declarations';

export function sortValuePairs(array: ValuePair[]): ValuePair[] {
  return array.sort((left, right) => {
    const leftValue: string = left.value.toLowerCase();
    const rightValue: string = right.value.toLowerCase();
    if (leftValue > rightValue) {
      return 1;
    }
    if (leftValue < rightValue) {
      return -1;
    }
    return 0;
  });
}
