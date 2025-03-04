import { ChangeDetectionStrategy, Component } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ServiceTaskModel } from '@app/declarations';
import { EditServiceTaskComponent } from '@app/dialogs';
import { createFakeId, filterNotNil, isNonEmptyArray } from '@app/functions';
import { ServiceTasksActions, ServiceTasksState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-admin-panel-service-tasks-page',
  templateUrl: './admin-panel-service-tasks-page.component.html',
  styleUrls: ['./admin-panel-service-tasks-page.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AdminPanelServiceTasksPageComponent {
  public readonly serviceTasks$: Observable<ServiceTaskModel[]> = this.store.select(ServiceTasksState);
  public readonly isEmpty$: Observable<boolean> = this.serviceTasks$.pipe(
    map((serviceTasks: ServiceTaskModel[]) => !isNonEmptyArray(serviceTasks))
  );

  constructor(private readonly matDialog: MatDialog, private readonly store: Store) {}

  public openServiceTaskCreationDialog(): void {
    this.matDialog
      .open(EditServiceTaskComponent, {
        data: { id: createFakeId() }
      })
      .afterClosed()
      .pipe(filterNotNil())
      .subscribe((result: ServiceTaskModel) => this.store.dispatch(new ServiceTasksActions.Create(result)));
  }

  public editServiceTask(serviceTask: ServiceTaskModel): void {
    this.store.dispatch(new ServiceTasksActions.Edit(serviceTask));
  }

  public deleteServiceTask(serviceTask: ServiceTaskModel): void {
    this.store.dispatch(new ServiceTasksActions.Delete(serviceTask.id));
  }
}
