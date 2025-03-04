import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { UserRole } from '@app/declarations/enums/user-role.enum';
import { StorageContract } from '@app/services';

@Component({
  selector: 'app-contact-card',
  templateUrl: './contact-card.component.html',
  styleUrls: ['./contact-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ContactCardComponent {
  @Input()
  public contact: StorageContract;

  @Output()
  public edit: EventEmitter<void> = new EventEmitter();

  @Output()
  public remove: EventEmitter<void> = new EventEmitter();

  public userRole: typeof UserRole = UserRole;
}
