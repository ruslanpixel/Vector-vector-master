import { FileExtension } from '@app/declarations/enums/file-extension.enum';

export const CONTENT_TYPE_COLLECTION: Map<FileExtension, string[]> = new Map<FileExtension, string[]>([
  [FileExtension.Pdf, ['application/pdf']],
  [FileExtension.Jpeg, ['image/jpeg', 'image/x-citrix-jpeg']],
  [FileExtension.Gif, ['image/gif']],
  [FileExtension.Png, ['image/png', 'image/x-citrix-png', 'image/x-png']],
  [FileExtension.Bmp, ['image/bmp']],
  [FileExtension.Zip, ['application/zip']]
]);
