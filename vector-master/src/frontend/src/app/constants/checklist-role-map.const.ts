import { ChecklistRole } from '@app/declarations/enums/checklist-role.enum';
import { UserRole } from '@app/declarations/enums/user-role.enum';

export const checklistRoleToUserRoleMap: Map<ChecklistRole, UserRole> = new Map<ChecklistRole, UserRole>([
  [ChecklistRole.Teamleader, UserRole.teamleader],
  [ChecklistRole.ProjectManager, UserRole.projectManager]
]);

export const userRoleToChecklistRoleMap: Map<string, ChecklistRole> = new Map<UserRole, ChecklistRole>([
  [UserRole.teamleader, ChecklistRole.Teamleader],
  [UserRole.projectManager, ChecklistRole.ProjectManager]
]);
