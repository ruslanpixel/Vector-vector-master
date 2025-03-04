import { Duration } from '../interfaces';
import { DocumentInfoModel } from './document-info.model';

export interface StageMarkDetailUpdateModel {
  dateRange: Duration;
  description: string;
  documents: DocumentInfoModel[];
  teamIds: string[];
}
