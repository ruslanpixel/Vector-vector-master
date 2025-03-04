import { AsyncPipe } from '@angular/common';
import { Pipe, PipeTransform } from '@angular/core';
import { isNullOrUndefined } from '@app/functions';
import { MarksTreeState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Pipe({
  name: 'markTitleAsync'
})
export class MarkTitleAsyncPipe implements PipeTransform {
  constructor(private readonly store: Store, private readonly asyncPipe: AsyncPipe) {}
  public transform(markId: string): string {
    if (isNullOrUndefined(markId)) {
      return '';
    }
    const markTitle$: Observable<string> = this.store.select(MarksTreeState.getMarkTitleById(markId));
    return this.asyncPipe.transform(markTitle$);
  }
}
