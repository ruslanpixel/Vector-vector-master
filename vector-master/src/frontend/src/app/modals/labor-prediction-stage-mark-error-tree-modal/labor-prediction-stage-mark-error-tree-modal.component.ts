import { AfterViewInit, ChangeDetectionStrategy, Component, Inject, ViewChild, ViewEncapsulation } from '@angular/core';
import { MODAL_DATA_TOKEN } from '@app/constants';
import {
  LaborPredictionStageMarkErrorTreeProjectModel,
  LaborPredictionStageMarkErrorTreeStageMarkModel,
  LaborPredictionStageMarkErrorTreeStageModel,
  PermissionName,
  PermissionType,
  StageMarkDetailTab,
  StageMarkDrawerData,
  TreeNode
} from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { StageMarkDetailComponent } from '@app/drawers/stage-mark-detail';
import { DrawersService } from '@app/features/drawer/services/drawers.service';
import { TreeComponent } from '@app/features/tree/components/tree/tree.component';
import { filterTruthy, getPermissionString } from '@app/functions';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';

interface TreeNodeData {
  type: 'project' | 'stage' | 'stageMark';
  data:
    | LaborPredictionStageMarkErrorTreeProjectModel
    | LaborPredictionStageMarkErrorTreeStageModel
    | LaborPredictionStageMarkErrorTreeStageMarkModel;
}

@Component({
  selector: 'app-labor-prediction-stage-mark-error-tree-modal',
  templateUrl: './labor-prediction-stage-mark-error-tree-modal.component.html',
  styleUrls: ['./labor-prediction-stage-mark-error-tree-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LaborPredictionStageMarkErrorTreeModalComponent implements AfterViewInit {
  @ViewChild(TreeComponent) public treeComponent: TreeComponent<TreeNodeData>;

  public treeDataSource: TreeNode<
    TreeNodeData
  >[] = LaborPredictionStageMarkErrorTreeModalComponent.convertProjectsToTreeNodes(this.tree);

  public readonly canOpenStageMarkParameters$: Observable<boolean> = this.store.select(
    CurrentUserState.hasTargetPermission(
      getPermissionString(PermissionName.StageMarkParameterValues, PermissionType.Read)
    )
  );

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly tree: LaborPredictionStageMarkErrorTreeProjectModel[],
    private readonly modalRef: ModalRef<string>,
    private readonly drawersService: DrawersService,
    private readonly store: Store
  ) {}

  public close(): void {
    this.modalRef.close();
  }

  public openStageMarkDrawer(stageMarkId: string): void {
    this.canOpenStageMarkParameters$.pipe(take(1), filterTruthy()).subscribe(() => {
      this.drawersService.open<StageMarkDetailComponent, StageMarkDrawerData>(StageMarkDetailComponent, {
        data: {
          stageMarkId,
          canEdit: false,
          tab: StageMarkDetailTab.Parameters
        },
        float: 'right',
        closeOnBackdropClick: true,
        hasBackdrop: true
      });
    });
  }

  public ngAfterViewInit(): void {
    this.treeComponent.expandAll();
  }

  private static convertProjectsToTreeNodes(
    projects: LaborPredictionStageMarkErrorTreeProjectModel[]
  ): TreeNode<TreeNodeData>[] {
    return projects.map((project: LaborPredictionStageMarkErrorTreeProjectModel) => {
      const childStageNodes: TreeNode<
        TreeNodeData
      >[] = LaborPredictionStageMarkErrorTreeModalComponent.convertStagesToTreeNodes(project.stages, project.projectId);

      return {
        id: project.projectId,
        parentId: null,
        name: project.projectName,
        data: {
          type: 'project',
          data: project
        },
        children: childStageNodes
      };
    });
  }

  private static convertStagesToTreeNodes(
    stages: LaborPredictionStageMarkErrorTreeStageModel[],
    parentId: string
  ): TreeNode<TreeNodeData>[] {
    return stages.map((stage: LaborPredictionStageMarkErrorTreeStageModel) => {
      const childStageMarkNodes: TreeNode<
        TreeNodeData
      >[] = LaborPredictionStageMarkErrorTreeModalComponent.convertStageMarksToTreeNodes(
        stage.stageMarks,
        stage.stageId
      );

      return {
        id: stage.stageId,
        parentId,
        name: stage.stageName,
        data: {
          type: 'stage',
          data: stage
        },
        children: childStageMarkNodes
      };
    });
  }

  private static convertStageMarksToTreeNodes(
    stageMarks: LaborPredictionStageMarkErrorTreeStageMarkModel[],
    parentId: string
  ): TreeNode<TreeNodeData>[] {
    return stageMarks.map((stageMark: LaborPredictionStageMarkErrorTreeStageMarkModel) => {
      return {
        id: stageMark.stageMarkId,
        parentId,
        name: stageMark.stageMarkName,
        data: {
          type: 'stageMark',
          data: stageMark
        },
        children: []
      };
    });
  }
}
