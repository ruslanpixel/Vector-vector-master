import { RoleEntryRoute } from '@app/declarations';
import { UserRole } from '@app/declarations/enums/user-role.enum';

/** @deprecated */
export const ROLE_ENTRY_ROUTE_CONST: Map<string, RoleEntryRoute> = new Map([
  [UserRole.admin, { route: '/admin-panel', priority: 7 }],
  [UserRole.user, { route: '/timesheet', priority: 1 }],
  [UserRole.teamleader, { route: '/planning', priority: 2 }],
  [UserRole.projectManager, { route: '/projects', priority: 3 }],
  [UserRole.director, { route: '/work-plan', priority: 5 }],
  [UserRole.economist, { route: '/projects', priority: 4 }],
  [UserRole.accountManager, { route: '/admin-panel', priority: 6 }]
]);
