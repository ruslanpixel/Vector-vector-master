import { SafeUrl } from '@angular/platform-browser';

import { CounterPartType } from '../enums/counterpart-type.enum';

export interface CounterPartModel {
  id: string;
  isDeleted: boolean;
  legalStatus: CounterPartType;
  description: string;
  fullName: string;
  taxpayerNumber: number;
  industrialEnterprisesClassifier: string;
  hasImage: boolean;
  imageUrl?: SafeUrl;
}
