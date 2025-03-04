import { HttpResponse } from '@angular/common/http';

import { blobToFile } from './blob-to-file.function';
import { isNullOrUndefined } from './is-null-or-undefined.function';

export function httpResponseBlobToFile(response: HttpResponse<Blob>): File {
  const contentDispositionContent: string = response.headers.get('Content-Disposition');
  return blobToFile(response.body, getFileNameFromContentDispositionHeader(contentDispositionContent));
}

function getFileNameFromContentDispositionHeader(contentDispositionContent: string): string {
  if (isNullOrUndefined(contentDispositionContent) || !contentDispositionContent.includes('attachment')) {
    return '';
  }

  if (contentDispositionContent.includes('filename*=UTF-8')) {
    const encodedFileName: string = contentDispositionContent.match(/filename\*=UTF-8''(.*)$/)[1];
    return decodeURIComponent(encodedFileName);
  }

  const fileName: string = contentDispositionContent.match(/filename=(.*);/)[1];
  return fileName;
}
