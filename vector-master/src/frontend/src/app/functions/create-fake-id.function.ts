import { FAKE_SUFFIX } from '@app/constants';
import { Guid } from 'guid-typescript';

export function createFakeId(): string {
  return `${Guid.create().toString()}${FAKE_SUFFIX}`;
}
