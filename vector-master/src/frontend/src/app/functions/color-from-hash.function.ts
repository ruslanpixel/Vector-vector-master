// tslint:disable:no-bitwise
export function colorFromHash(hash: number): string {
  let hex: string =
    ((hash >> 24) & 0xff).toString(16) +
    ((hash >> 16) & 0xff).toString(16) +
    ((hash >> 8) & 0xff).toString(16) +
    (hash & 0xff).toString(16);
  hex += '000000';
  return `#${hex.substring(0, 6)}`;
}
