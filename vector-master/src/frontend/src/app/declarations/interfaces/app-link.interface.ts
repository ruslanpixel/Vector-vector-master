import { DefaultPage, PermissionGroupName } from '../enums';

export interface AppLink {
  title: string;
  url: string;
  defaultPageRelation: DefaultPage;
  requiredPermissionGroupName: PermissionGroupName;
}
