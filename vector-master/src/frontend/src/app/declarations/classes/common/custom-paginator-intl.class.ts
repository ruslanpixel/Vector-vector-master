import { Injectable } from '@angular/core';
import { MatPaginatorIntl } from '@angular/material/paginator';

@Injectable()
export class CustomPaginatorIntl extends MatPaginatorIntl {
  public firstPageLabel: string = 'Первая страница';
  public lastPageLabel: string = 'Последняя страница';
  public itemsPerPageLabel: string = 'Элементов на странице:';
  public nextPageLabel: string = 'Следующая страница';
  public previousPageLabel: string = 'Предыдущая страница';

  public outOfLabel: string = 'из';

  // Look at: https://stackoverflow.com/questions/46869616/how-to-use-matpaginatorintl
  public getRangeLabel = (page: number, pageSize: number, length: number): string => {
    if (length === 0 || pageSize === 0) {
      return `0 ${this.outOfLabel} ${length}`;
    }
    length = Math.max(length, 0);
    const startIndex: number =
      page * pageSize > length ? (Math.ceil(length / pageSize) - 1) * pageSize : page * pageSize;

    const endIndex: number = Math.min(startIndex + pageSize, length);
    return `${startIndex + 1} - ${endIndex} ${this.outOfLabel} ${length}`;
  };
}
