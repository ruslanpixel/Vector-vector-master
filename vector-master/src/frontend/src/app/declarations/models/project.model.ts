import { SafeUrl } from '@angular/platform-browser';
import { CounterPartModel, IndirectCostsRatioModel } from '@app/declarations';
import { Duration } from '@app/declarations/interfaces/duration.interface';
import { ContactModel } from '@app/declarations/models/contact.model';

export interface ProjectModel {
  id: string;
  createdById?: string;

  createdDate: Date;
  allowedUserIds: string[];
  projectManagerId: string;
  income: number;
  name: string;
  code: string;
  shortName: string;
  startDate?: Date;
  endDate?: Date;
  dateRange?: Duration;
  availableDateRange?: Duration;
  currency: string;
  indirectCostsRatio: IndirectCostsRatioModel;
  customerId?: string;
  customer?: CounterPartModel;
  contractNumber: string;
  contractDate: Date;

  customerManagerContact: ContactModel;
  customerContacts: ContactModel[];

  imageUrl?: SafeUrl;
  hasImage?: boolean;
}
