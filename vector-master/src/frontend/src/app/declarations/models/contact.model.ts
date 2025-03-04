import { BackendItemModel } from '@app/services/selector.service';

export interface ContactModel extends BackendItemModel {
  id: string;
  counterpartyId: string;
  fullName: string;

  position?: string;
  workPhone?: string;
  mobilePhone?: string;
  email?: string;
}
