import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { ServiceTaskModel } from '@app/declarations';
import { DeleteConfirmComponent, EditServiceTaskComponent } from '@app/dialogs';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-service-task-card',
  templateUrl: './service-task-card.component.html',
  styleUrls: ['./service-task-card.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ServiceTaskCardComponent {
  @Input() public serviceTask: ServiceTaskModel;
  @Output() public serviceTaskToEdit: EventEmitter<ServiceTaskModel> = new EventEmitter<ServiceTaskModel>();
  @Output() public serviceTaskToDelete: EventEmitter<ServiceTaskModel> = new EventEmitter<ServiceTaskModel>();

  constructor(private readonly _matDialog: MatDialog) {}

  public openEditDialog(): void {
    this._matDialog
      .open(EditServiceTaskComponent, {
        data: this.serviceTask
      })
      .afterClosed()
      .pipe(filter((result: ServiceTaskModel) => result !== undefined))
      .subscribe((result: ServiceTaskModel) => {
        this._handleToEdit(result);
      });
  }

  public openDeleteDialog(): void {
    this._matDialog
      .open(DeleteConfirmComponent, {
        data: this.serviceTask.name
      })
      .afterClosed()
      .pipe(filter((result: boolean) => result !== undefined))
      .subscribe(() => {
        this._handleToDelete(this.serviceTask);
      });
  }

  private _handleToEdit(serviceTask: ServiceTaskModel): void {
    this.serviceTaskToEdit.emit(serviceTask);
  }

  private _handleToDelete(serviceTask: ServiceTaskModel): void {
    this.serviceTaskToDelete.emit(serviceTask);
  }
}
