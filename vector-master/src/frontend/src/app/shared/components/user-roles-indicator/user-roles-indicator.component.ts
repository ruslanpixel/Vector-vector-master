import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-user-roles-indicator',
  templateUrl: './user-roles-indicator.component.html',
  styleUrls: ['./user-roles-indicator.component.scss']
})
export class UserRolesIndicatorComponent {
  @Input() public hasRoles: boolean = false;
}
