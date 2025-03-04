import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'pathDisplay'
})
export class PathDisplayPipe implements PipeTransform {
  private static readonly separator: string = ' > ';

  public transform(path: string[]): string {
    return path.join(PathDisplayPipe.separator);
  }
}
