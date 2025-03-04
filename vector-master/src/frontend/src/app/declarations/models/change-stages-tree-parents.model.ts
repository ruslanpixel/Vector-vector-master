import { StageIndexesModel } from './stage-indexes.model';

export interface StageParentMoveModel {
  stageId: string;
  oldParentStageId: string;
  newParentStageId: string;
}

export interface ChangeStagesTreeParentsModel {
  projectId: string;
  parentMoves: StageParentMoveModel[];
  tree: StageIndexesModel;
}
