import { Injectable } from '@angular/core';
import { Duration, ProjectStagesTree } from '@app/declarations';
import { MasterStageMarkCurrentMarkModel } from '@app/declarations/models/master-stage-mark-current-mark.model';
import { MasterStageMarkModel } from '@app/declarations/models/master-stage-mark.model';
import { isNullOrUndefined, sortTreeByStagesIndexes } from '@app/functions';
import { ProjectsRequestsService } from '@app/services';
import { CurrentMasterStageMarkState, MasterStageMarkState } from '@app/stores';
import { Store } from '@ngxs/store';
import { combineLatest, forkJoin, Observable } from 'rxjs';
import { distinctUntilKeyChanged, filter, map, shareReplay, switchMap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class StageMarkCreationWizardService {
  public readonly masterStageMark$: Observable<MasterStageMarkModel> = this.store
    .select(MasterStageMarkState)
    .pipe(shareReplay(1));

  public readonly currentMasterStageMark$: Observable<MasterStageMarkCurrentMarkModel> = this.store
    .select(CurrentMasterStageMarkState)
    .pipe(shareReplay(1));

  public readonly originalStagesTree$: Observable<ProjectStagesTree[]> = this.masterStageMark$.pipe(
    distinctUntilKeyChanged('projectId'),
    filter((masterStageMark: MasterStageMarkModel) => !isNullOrUndefined(masterStageMark.projectId)),
    switchMap((masterStageMark: MasterStageMarkModel) =>
      forkJoin([
        this.projectsRequestsService.getStagesTreeWithStageMarks(masterStageMark.projectId),
        this.projectsRequestsService.getStageIndexes(masterStageMark.projectId)
      ])
    ),
    map(([backendTree, indexes]) =>
      isNullOrUndefined(indexes) ? backendTree : sortTreeByStagesIndexes(backendTree, indexes.stages)
    ),
    shareReplay(1)
  );

  public readonly durationLimitation$: Observable<Duration> = combineLatest([
    this.originalStagesTree$,
    this.masterStageMark$
  ]).pipe(
    map(([tree, masterStageMark]) => this.getStageDurationLimitation(tree, masterStageMark.stageId)),
    shareReplay(1)
  );

  public readonly notAvailableMarkIds$: Observable<string[]> = combineLatest([
    this.originalStagesTree$,
    this.masterStageMark$
  ]).pipe(
    map(([tree, masterStageMark]) => {
      return isNullOrUndefined(masterStageMark.stageId)
        ? []
        : StageMarkCreationWizardService.getUnavailableMarksFromStagesTreeNodes(tree, masterStageMark.stageId);
    })
  );

  constructor(private readonly projectsRequestsService: ProjectsRequestsService, private readonly store: Store) {}

  private getStageDurationLimitation(treeNodes: ProjectStagesTree[], selectedStageId: string): Duration {
    const nodeToProcess: ProjectStagesTree[] = [...treeNodes];
    while (nodeToProcess.length !== 0) {
      const node: ProjectStagesTree = nodeToProcess.pop();
      if (node.id === selectedStageId) {
        return node.dateRange;
      }

      nodeToProcess.push(...node.children);
    }

    return null;
  }

  private static getUnavailableMarksFromStagesTreeNodes(
    treeNode: ProjectStagesTree[],
    selectedStageId: string
  ): string[] {
    const result: any[] = [];

    const process: (elements: ProjectStagesTree[]) => boolean = (elements: ProjectStagesTree[]): boolean => {
      for (const element of elements) {
        if (element.id === selectedStageId) {
          result.push(...element.marks.map(mark => mark.mark.id));
          return true;
        }

        const foundedInChildren: boolean = process(element.children);
        if (foundedInChildren) {
          return true;
        }
      }
    };

    process(treeNode);
    return result;
  }
}
