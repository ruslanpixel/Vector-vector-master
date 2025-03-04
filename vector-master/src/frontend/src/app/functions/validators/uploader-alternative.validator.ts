import { FormGroup, ValidationErrors, ValidatorFn } from '@angular/forms';

export function uploaderAlternativeValidator(): ValidatorFn {
  return (form: FormGroup): ValidationErrors | null => {
    const attacherIsEmpty: boolean = form.get('documentsAttacher').value.length === 0;
    const uploaderIsEmpty: boolean = form.get('documentsUploader').value.length === 0;
    return attacherIsEmpty && uploaderIsEmpty ? { documentsErrors: true } : null;
  };
}
