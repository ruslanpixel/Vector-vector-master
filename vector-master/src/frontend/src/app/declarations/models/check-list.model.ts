import { ChecklistRole } from '../enums/checklist-role.enum';

export interface CheckListModel {
  inspectorOrder: ChecklistRole[];
  items: CheckListItemModel[];
}

export interface CheckListItemModel {
  id?: string;
  name: string;
  inspectors: boolean[];
}
