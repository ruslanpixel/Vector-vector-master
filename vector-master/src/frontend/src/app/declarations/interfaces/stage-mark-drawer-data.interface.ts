import { StageMarkDetailTab } from '../enums';

export interface StageMarkDrawerData {
  stageMarkId: string;
  canEdit: boolean;
  tab?: StageMarkDetailTab;
}
