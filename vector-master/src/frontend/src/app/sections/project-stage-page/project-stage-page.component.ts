import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlaneTreeNode, StageModel } from '@app/declarations';
import { filterNotNil } from '@app/functions';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { StagesTreeStorageService } from '@app/services/stages-tree-storage.service';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';

import { StageEconomicService } from './services/stage-economic.service';

@Component({
  selector: 'app-project-stage-page',
  templateUrl: './project-stage-page.component.html',
  styleUrls: ['./project-stage-page.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [StageEconomicService]
})
export class ProjectStagePageComponent {
  public readonly selectedStage$: Observable<StageModel>;
  public readonly isStageLoading$: Observable<boolean>;

  constructor(
    private readonly selectedStageService: SelectedStageService,
    private readonly stagesTreeStorageService: StagesTreeStorageService
  ) {
    this.selectedStage$ = this.selectedStageService.selectedStage$.pipe(filterNotNil());
  }

  public editStage(model: StageModel): void {
    this.stagesTreeStorageService.tree$.pipe(take(1)).subscribe((tree: PlaneTreeNode[]) => {
      const targetNode: PlaneTreeNode = tree.find((node: PlaneTreeNode) => node.id === model.id);
      this.stagesTreeStorageService.editStage(targetNode);
    });
  }
}
