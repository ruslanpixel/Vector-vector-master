import { Component, Input } from '@angular/core';
import { ContactModel } from '@app/declarations/models/contact.model';

@Component({
  selector: 'app-contact-tooltip',
  templateUrl: './contact-tooltip.component.html',
  styleUrls: ['./contact-tooltip.component.scss']
})
export class ContactTooltipComponent {
  @Input()
  public contact: ContactModel;
}
