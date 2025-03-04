import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { SharedModule } from '@app/shared/shared.module';

import { ContactCardComponent } from './components/contact-card/contact-card.component';
import { CounterpartyInfoComponent } from './components/counterparty-info/counterparty-info.component';
import { DirectoriesContactsPageRoutingModule } from './directories-contacts-page-routing.module';
import { DirectoriesContactsPageComponent } from './directories-contacts-page.component';

@NgModule({
  declarations: [DirectoriesContactsPageComponent, ContactCardComponent, CounterpartyInfoComponent],
  imports: [CommonModule, SharedModule, DirectoriesContactsPageRoutingModule],
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class DirectoriesContactsPageModule {}
