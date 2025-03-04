import { FAKE_SUFFIX } from '@app/constants';

export function isFakeId(id: string): boolean {
  return id.includes(FAKE_SUFFIX);
}
