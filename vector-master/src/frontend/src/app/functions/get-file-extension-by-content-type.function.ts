import { CONTENT_TYPE_COLLECTION } from '@app/constants/content-type-collection.const';
import { FileExtension } from '@app/declarations/enums/file-extension.enum';

import { isNullOrUndefined } from './is-null-or-undefined.function';

interface ContentTypesToFileExtensionPair {
  contentTypes: string[];
  fileExtension: FileExtension;
}

export function getFileExtensionByContentType(contentType: string): FileExtension {
  const contentTypeToFileExtensionPairs: ContentTypesToFileExtensionPair[] = Array.from(
    CONTENT_TYPE_COLLECTION
  ).map(([fileExtension, contentTypes]: [FileExtension, string[]]) => ({ fileExtension, contentTypes }));

  const contentTypeToFileExtensionPair: ContentTypesToFileExtensionPair = contentTypeToFileExtensionPairs.find(
    (pair: ContentTypesToFileExtensionPair) => {
      return pair.contentTypes.includes(contentType);
    }
  );

  if (!isNullOrUndefined(contentTypeToFileExtensionPair)) {
    return contentTypeToFileExtensionPair.fileExtension;
  }

  return FileExtension.None;
}
