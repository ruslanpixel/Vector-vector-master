import { Predicate } from '@angular/core';

import { SortOrder } from '../enums/sort-order.enum';
import { ReportLegendModel } from '../models/report-legend.model';
import { ValuePair } from './value-pair.interface';

export interface Column {
  name: string;
  values: ValuePair[];
  sortOrder: SortOrder;
  hasFilter: boolean;
  hasSorting: boolean;
  sortFunction: (rows: ReportLegendModel[]) => ReportLegendModel[];
  filterPredicate: Predicate<ReportLegendModel>;
  filteredItems: Set<string>;
  isVisible: boolean;
  entityName: string;
}
