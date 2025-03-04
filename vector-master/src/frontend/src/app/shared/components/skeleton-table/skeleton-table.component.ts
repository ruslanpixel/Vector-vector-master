import { Component, Input } from '@angular/core';
import { CallableFunctionType } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { BehaviorSubject, Subject } from 'rxjs';

export interface ColumnDeclaration {
  title: string;
  path: string;
  postprocessor?: CallableFunctionType<string>;
}

@Component({
  selector: 'app-skeleton-table',
  templateUrl: './skeleton-table.component.html',
  styleUrls: ['./skeleton-table.component.scss']
})
export class SkeletonTableComponent {
  public get columnPaths(): string[] {
    return this.displayedColumns.map((column: ColumnDeclaration) => column.path);
  }

  @Input()
  public set dataSource(value: object[]) {
    this.dataSource$.next(value);
  }

  @Input()
  public set loadingRowsCount(value: number) {
    this.loadingDataSource$.next(Array(value).fill(null));
  }
  public dataSource$: Subject<object[]> = new BehaviorSubject([]);
  public loadingDataSource$: BehaviorSubject<null[]> = new BehaviorSubject([]);

  @Input()
  public displayedColumns: ColumnDeclaration[];

  @Input()
  public loading: boolean;

  public getElementValueForColumnDeclaration(column: ColumnDeclaration, value: object): string {
    const deepValue: unknown = this.getDeepPathValue(column.path, value);
    return !isNullOrUndefined(column.postprocessor) ? column.postprocessor.call(undefined, deepValue) : deepValue;
  }

  private getDeepPathValue(path: string, value: object): unknown {
    let currentElement: object = value;
    path.split('.').forEach((pathPart: string) => {
      currentElement = currentElement[pathPart];
    });

    return currentElement;
  }
}
