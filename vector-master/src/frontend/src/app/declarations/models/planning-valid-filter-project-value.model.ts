import { ValuePair } from '../interfaces/value-pair.interface';

export interface PlanningValidFilterProjectValueModel {
  id: string;
  name: string;
  shortName: string;
  code: string;
  stages: ValuePair[];
}
