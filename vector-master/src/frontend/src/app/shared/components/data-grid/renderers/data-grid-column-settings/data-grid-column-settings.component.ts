import { ChangeDetectionStrategy, Component, TrackByFunction, ViewEncapsulation } from '@angular/core';
import { DataGridColumnSetting } from '@app/declarations';
import { DataGridManipulator } from '@app/declarations/classes/common';
import { isNullOrUndefined } from '@app/functions';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { Observable } from 'rxjs';
import { take } from 'rxjs/operators';

@Component({
  selector: 'app-data-grid-column-settings',
  templateUrl: './data-grid-column-settings.component.html',
  styleUrls: ['./data-grid-column-settings.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DataGridColumnSettingsComponent<rowDataT> implements ICellRendererAngularComp {
  public isOpen: boolean = false;
  public settings$: Observable<DataGridColumnSetting[]>;

  private manipulator: DataGridManipulator<rowDataT>;

  public refresh(params: ICellRendererParams): boolean {
    this.manipulator = params['manipulator'];
    this.settings$ = this.manipulator.columnSettings$;
    return true;
  }

  public agInit(params: ICellRendererParams): void {
    this.refresh(params);
  }

  public open(): void {
    this.isOpen = true;
  }

  public close(): void {
    this.isOpen = false;
  }

  public onOverlayDetach(): void {
    this.close();
  }

  public updateSettingsState(setting: DataGridColumnSetting, isVisible: boolean): void {
    if (isNullOrUndefined(setting) || isNullOrUndefined(isVisible)) {
      return;
    }
    const isValueChanged: boolean = setting.isVisible !== isVisible;
    if (!isValueChanged) {
      return;
    }

    this.updateColumnSetting(setting.colId, isVisible);
  }

  public readonly trackByColId: TrackByFunction<DataGridColumnSetting> = (
    _: number,
    item: DataGridColumnSetting
  ): string => {
    return item.colId;
  };

  private updateColumnSetting(colId: string, isVisible: boolean): void {
    this.settings$.pipe(take(1)).subscribe((settings: DataGridColumnSetting[]) => {
      const updatedSettings: DataGridColumnSetting[] = settings.map((currentSetting: DataGridColumnSetting) => {
        if (currentSetting.colId === colId) {
          return {
            ...currentSetting,
            isVisible
          };
        }
        return currentSetting;
      });
      this.manipulator.updateColumnSettingsAndSetColumnsVisibility(updatedSettings);
    });
  }
}
