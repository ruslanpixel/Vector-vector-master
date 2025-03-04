import { StageMarkStatus } from '../enums';
import { Duration } from '../interfaces';
import { DocumentInfoModel } from './document-info.model';

export interface StageMarkDetailModel {
  id: string;
  markId: string;
  name: string;
  dateRange: Duration;
  description: string;
  status: StageMarkStatus;
  documents: DocumentInfoModel[];
  teamIds: string[];
  projectId: string;
  projectName: string;
  projectManagerId: string;
  markDescription: string;
  largestChildrenDuration: Duration;
  parentDuration: Duration;
  stageId: string;
  stageName: string;
  labor: number;
}
