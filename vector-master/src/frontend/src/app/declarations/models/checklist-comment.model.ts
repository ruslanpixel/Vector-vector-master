import { ChecklistRole } from '../enums/checklist-role.enum';

export interface ChecklistCommentAttachment {
  id: string;
  name: string;
  size: number;
  contentType: string;
  iterationCommentId?: string;
  uploaded?: boolean;
}

export interface ChecklistComment {
  id: string;
  createdById: string;
  text: string;
  createdByCheckingRole: ChecklistRole;
  attachments: ChecklistCommentAttachment[];
  isService: boolean;
  iterationId?: string;
}
