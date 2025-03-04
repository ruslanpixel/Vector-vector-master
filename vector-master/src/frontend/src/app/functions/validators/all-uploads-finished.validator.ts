import { ValidationErrors, ValidatorFn } from '@angular/forms';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';
import { DocumentsUploaderComponent } from '@app/shared/components';

export function allUploadsFinishedValidator(uploaderComponent: DocumentsUploaderComponent): ValidatorFn {
  return (): ValidationErrors | null => {
    return isNullOrUndefined(uploaderComponent) || uploaderComponent.allDocumentsUploadedSuccessfully
      ? null
      : { allUploadsFinished: false };
  };
}
