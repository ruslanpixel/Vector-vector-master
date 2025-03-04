import { ChangeDetectionStrategy, Component, ElementRef, ViewChild } from '@angular/core';
import { REGEXP_PATTERNS } from '@app/constants/regexp-patterns.const';
import { ViewableDocument } from '@app/declarations';
import { DocumentViewerService } from '@app/features/document-viewer/services/document-viewer.service';
import { filterNotNil } from '@app/functions';
import { combineLatest, Observable } from 'rxjs';
import { first, map, startWith } from 'rxjs/operators';

/** @deprecated update UI and move to PupaKit */
@Component({
  selector: 'app-document-viewer-pagination-control',
  templateUrl: './document-viewer-pagination-control.component.html',
  styleUrls: ['./document-viewer-pagination-control.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DocumentViewerPaginationControlComponent {
  public readonly selectedPageNumber$: Observable<number> = this.documentViewerService.pageNumber$.pipe(startWith(1));

  @ViewChild('inputPage', { static: false })
  public input: ElementRef<HTMLInputElement>;

  public readonly pageCount$: Observable<number> = this.documentViewerService.pageCount$;

  public readonly isVisible$: Observable<boolean> = combineLatest([
    this.documentViewerService.controlsAreVisible$,
    this.pageCount$
  ]).pipe(map(([controlsAreVisible, pageCount]) => controlsAreVisible && pageCount > 1));

  constructor(private readonly documentViewerService: DocumentViewerService) {}

  public prevPage(event: MouseEvent): void {
    event.stopPropagation();
    this.documentViewerService.currentDocument$.pipe(first(), filterNotNil()).subscribe((data: ViewableDocument) => {
      this.setPageNumber((data.pageNumber - 1).toString(), data);
    });
  }

  public nextPage(event: MouseEvent): void {
    event.stopPropagation();
    this.documentViewerService.currentDocument$.pipe(first(), filterNotNil()).subscribe((data: ViewableDocument) => {
      this.setPageNumber((data.pageNumber + 1).toString(), data);
    });
  }

  public setNumber(value: string): void {
    this.documentViewerService.currentDocument$.pipe(first(), filterNotNil()).subscribe((data: ViewableDocument) => {
      this.setPageNumber(value.toString(), data);
    });
  }

  private setPageNumber(value: string, documentData: ViewableDocument): void {
    const maxPageCount: number = documentData.pageCount;
    if (value.length > String(maxPageCount).length) {
      this.input.nativeElement.value = String(maxPageCount);
    }
    const page: number = this.getPageNumber(Number.parseFloat(value), documentData);

    if (!REGEXP_PATTERNS.onlyNumbers.test(value) && value !== '') {
      this.input.nativeElement.value = String(page);
    }

    if (page === documentData.pageNumber) {
      return;
    }

    this.documentViewerService.pageNumber$.next(page);
  }

  private readonly getPageNumber = (page: number, documentData: ViewableDocument): number => {
    if (Number.isNaN(page) || page < 1) {
      return 1;
    }
    if (page > documentData.pageCount) {
      return documentData.pageCount;
    }
    return page;
  };
}
