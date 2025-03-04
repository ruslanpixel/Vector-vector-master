import { FAKE_SUFFIX } from '@app/constants';

import { isFakeId } from './is-fake-id.function';

export function getIdWithoutFakeSuffix(id: string): string {
  if (isFakeId(id)) {
    return id.replace(FAKE_SUFFIX, '');
  }
  return id;
}
