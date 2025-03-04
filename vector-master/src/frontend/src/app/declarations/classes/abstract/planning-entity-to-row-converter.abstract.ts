import { PlanningRowData } from '@app/declarations/interfaces';

export abstract class PlanningEntityToRowConverter<rowDataT> {
  constructor(
    protected readonly parentRow: PlanningRowData,
    protected expandedRowIds: Set<string>,
    protected readonly needToExpand: boolean
  ) {}

  protected abstract convertEntityToRow(entity: rowDataT, needToExpand: boolean): PlanningRowData;

  public convertEntitiesToRows(entities: rowDataT[]): PlanningRowData[] {
    return entities.map((entity: rowDataT) => this.convertEntityToRow(entity, this.needToExpand));
  }
}
