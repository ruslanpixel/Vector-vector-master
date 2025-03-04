import { DocumentInfoModel } from '.';
import { DocumentRelationType } from '../enums/document-relation-type.enum';

export interface DocumentWithRelationModel extends DocumentInfoModel {
  type: DocumentRelationType;
}
