export interface StageIndexElementModel {
  id: string;
  children: StageIndexElementModel[];
}

export interface StageIndexesModel {
  stages: StageIndexElementModel[];
}
