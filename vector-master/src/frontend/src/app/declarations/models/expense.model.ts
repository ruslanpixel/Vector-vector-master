import { CounterPartModel, DocumentInfoModel } from '@app/declarations';

export interface ExpenseModel {
  id: string;
  documents: DocumentInfoModel[];
  name: string;
  amount: number;
  counterparty: CounterPartModel | null;
}
