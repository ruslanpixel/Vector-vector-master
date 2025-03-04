import { SelectOption } from '@meistersoft/pupakit/internal/api';

export interface TimesheetFilter {
  projects: SelectOption[];
  marks: SelectOption[];
  authors: SelectOption[];
}
