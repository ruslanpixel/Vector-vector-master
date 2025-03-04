import { DocumentInfoModel } from '@app/declarations';

export interface IncomeModel {
  id: string;
  documents: DocumentInfoModel[];
  name: string;
  amount: number;
  number: string;
  date: Date;
  prepayment: number;
}
