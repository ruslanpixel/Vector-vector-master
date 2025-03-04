export interface BaseRowModel {
  totalPlannedMinutes: number;
  totalAcceptedActualMinutes: number;
  totalNotAcceptedActualMinutes: number;
  deviation?: number;
}
