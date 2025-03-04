import { CdkDragDrop, CdkDragMove, CdkDragSortEvent } from '@angular/cdk/drag-drop';
import { Component, Input, OnDestroy, OnInit, TrackByFunction } from '@angular/core';
import { PlaneTreeNode } from '@app/declarations/interfaces/plane-tree-node.interface';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { AddingStageMarksManyService } from '@app/services/adding-stage-marks-many.service';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { SettingsStorageService } from '@app/services/settings-storage.service';
import { StagesTreeStorageService } from '@app/services/stages-tree-storage.service';
import { BehaviorSubject, Observable, of, ReplaySubject, Subscription } from 'rxjs';
import { distinctUntilChanged, filter, pluck, tap } from 'rxjs/operators';

@Component({
  selector: 'app-stage-element',
  templateUrl: './stage-element.component.html',
  styleUrls: ['./stage-element.component.scss']
})
export class StageElementComponent implements OnInit, OnDestroy {
  @Input()
  public isReorderingMode: boolean = false;
  private readonly newLevelThreshold: number = 50;

  private horizontalStartDragPosition: number = 0;
  private draggableElement: PlaneTreeNode = null;
  private draggableIndex: number = 0;

  public isNewLevel: boolean;
  public canInsert$: Observable<boolean> = of(true);
  public readonly currentVat$: Observable<number> = this.settingsStorageService.vat$;
  public readonly isEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly rootStagesCount$: ReplaySubject<number> = new ReplaySubject<number>(1);
  public readonly isLoading$: Observable<boolean> = this.stagesTreeStorageService.isLoading;
  public readonly filter$: Observable<string> = this.stagesTreeStorageService.adjustedFilter;
  public readonly currency$: Observable<string> = this.selectedProjectService.currency$;
  public readonly projectTotalCost$: Observable<number> = this.selectedProjectService.selectedProject$.pipe(
    notNil(),
    pluck('income')
  );

  public readonly tree$: Observable<PlaneTreeNode[]> = this.stagesTreeStorageService.tree$;

  private readonly subscription: Subscription = new Subscription();

  constructor(
    private readonly selectedProjectService: SelectedProjectService,
    private readonly selectedStageService: SelectedStageService,
    private readonly stagesTreeStorageService: StagesTreeStorageService,
    private readonly addingStageMarksManyService: AddingStageMarksManyService,
    private readonly settingsStorageService: SettingsStorageService
  ) {
    this.tree$
      .pipe(
        filter((tree: PlaneTreeNode[]) => tree.length !== 0),
        tap(() => {
          this.isEmpty$.next(false);
        })
      )
      .subscribe();
  }

  public ngOnInit(): void {
    this.resetDrag();
    this.subscription.add(this.handleCurrentStageIdChanges());
  }

  public ngOnDestroy(): void {
    this.subscription.unsubscribe();
  }

  public elementDragStarted(element: PlaneTreeNode, index: number): void {
    this.draggableElement = element;
    this.draggableIndex = index;
  }

  public elementDragMoved(event: CdkDragMove<unknown>): void {
    const currentHorizontalDragPosition: number = (event.event as MouseEvent).clientX;
    if (this.horizontalStartDragPosition < 0) {
      this.horizontalStartDragPosition = currentHorizontalDragPosition;
    }

    const distanceInPixels: number = currentHorizontalDragPosition - this.horizontalStartDragPosition;
    const isNewLevel: boolean = distanceInPixels > this.newLevelThreshold;

    if (this.isNewLevel !== isNewLevel) {
      this.isNewLevel = isNewLevel;
    }
  }

  public elementDropped(event: CdkDragDrop<PlaneTreeNode[]>): void {
    this.stagesTreeStorageService.changeElementsOrder({
      from: event.previousIndex,
      to: event.currentIndex,
      isNewLevel: this.isNewLevel,
      draggableIndex: this.draggableIndex
    });

    this.resetDrag();
  }

  public dragSorting(event: CdkDragSortEvent<unknown>): void {
    const currentIndex: number = event.currentIndex;
    this.canInsert$ = this.stagesTreeStorageService.canInsertAtIndex(
      this.draggableElement,
      this.draggableIndex,
      currentIndex
    );
  }

  public trackByFn: TrackByFunction<PlaneTreeNode> = (_: number, model: PlaneTreeNode): string => model.id;

  public toggleStageExpansion(model: PlaneTreeNode): void {
    this.stagesTreeStorageService.toggleStageExpansion(model);
  }

  public addStage(parentId: string): void {
    this.stagesTreeStorageService.addStage(parentId);
  }

  public editStage(model: PlaneTreeNode): void {
    this.stagesTreeStorageService.editStage(model);
  }

  public removeStage(id: string): void {
    this.stagesTreeStorageService.removeStage(id);
  }

  private resetDrag(): void {
    this.horizontalStartDragPosition = -1;
    this.draggableElement = null;
    this.isNewLevel = false;
  }

  private handleCurrentStageIdChanges(): Subscription {
    return this.selectedStageService.selectedStageId$
      .pipe(distinctUntilChanged())
      .subscribe((stageId: string) => this.selectStage(stageId));
  }

  private selectStage(stageId: string): void {
    if (!this.isReorderingMode) {
      this.stagesTreeStorageService.selectStage(stageId);
      this.addingStageMarksManyService.selectedStageId$.next(stageId);
    }
  }
}
