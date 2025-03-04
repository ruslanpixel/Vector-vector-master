export interface LaborPredictionErrorText<ContentT = any> {
  type: string;
  text: string;
  children: LaborPredictionErrorText[];
  content: ContentT;
}
