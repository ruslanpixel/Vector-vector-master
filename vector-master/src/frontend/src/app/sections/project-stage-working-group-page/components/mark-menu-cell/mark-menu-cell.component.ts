import { ChangeDetectionStrategy, Component, OnDestroy } from '@angular/core';
import { RichMarkWithTasksModel } from '@app/declarations';
import { AlertService } from '@app/services';
import { StageMarksRequestsService } from '@app/services/requests/stage-marks-requests.service';
import { SelectedStageService } from '@app/services/selected-stage.service';
import { WorkingGroupDataService } from '@app/services/working-group-data.service';
import { Subject } from 'rxjs';
import { catchError, first, switchMap, tap } from 'rxjs/operators';

import { BaseCellComponent } from '../base-cell.component';

@Component({
  selector: 'app-mark-menu-cell',
  templateUrl: './mark-menu-cell.component.html',
  styleUrls: ['./mark-menu-cell.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MarkMenuCellComponent extends BaseCellComponent<string[]> implements OnDestroy {
  private readonly unsubscribe$: Subject<void> = new Subject<void>();

  constructor(
    private readonly workingGroupDataService: WorkingGroupDataService,
    private readonly alertService: AlertService,
    private readonly stageMarksRequestsService: StageMarksRequestsService,
    private readonly selectedStageService: SelectedStageService
  ) {
    super();
  }
  public get canDelete(): boolean {
    return this.rowData.markData.tasksCount === 0;
  }

  public deleteMark(): void {
    this.workingGroupDataService.data$
      .pipe(
        first(),
        switchMap(marks => {
          const savedMark: RichMarkWithTasksModel = marks.find(mark => mark.stageMarkId === this.rowData.id);
          const savedMarkIndex: number = marks.findIndex(mark => mark.stageMarkId === this.rowData.id);
          this.workingGroupDataService.removeMark(this.rowData.id);
          return this.stageMarksRequestsService.delete(this.rowData.id).pipe(
            tap(() => this.selectedStageService.reloadTeams$.next()),
            catchError(() => {
              this.workingGroupDataService.restoreMark(savedMark, savedMarkIndex);
              throw 'Не удалось удалит марку' as string;
            })
          );
        })
      )
      .subscribe({
        error: (message: string): void => {
          this.alertService.error(message);
        }
      });
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }
}
