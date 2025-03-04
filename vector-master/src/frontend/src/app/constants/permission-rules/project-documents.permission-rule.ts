import { PermissionName, PermissionRule, PermissionType } from '@app/declarations';

export const PROJECT_DOCUMENTS_PERMISSION_RULE: PermissionRule = {
  permissionName: PermissionName.ProjectDocuments,
  requiredPermissionNames: [PermissionName.Projects],
  types: [
    {
      type: PermissionType.Read,
      additionalTypes: [],
      options: [],
      explanation: ''
    }
  ]
};
