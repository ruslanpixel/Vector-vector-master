export function blobToFile(binary: Blob, fileName: string): File {
  const resultFile: any = binary;
  resultFile.name = fileName;
  resultFile.lastModifiedDate = new Date();
  return resultFile as File;
}
