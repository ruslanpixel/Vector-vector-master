import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'byte'
})
export class BytePipe implements PipeTransform {
  public transform(bytes: number): string {
    if (isNaN(parseFloat(`${bytes}`)) || !isFinite(bytes)) {
      return '-';
    }

    if (bytes <= 0) {
      return '0';
    }

    const units: string[] = ['bytes', 'KB', 'MB', 'GB', 'TB', 'PB'];
    const value: number = Math.floor(Math.log(bytes) / Math.log(1024));

    return `${(bytes / Math.pow(1024, Math.floor(value))).toFixed(1)} ${units[value]}`;
  }
}
