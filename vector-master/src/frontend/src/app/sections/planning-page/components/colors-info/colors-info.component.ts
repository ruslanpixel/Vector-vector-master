import { ChangeDetectionStrategy, Component, ViewEncapsulation } from '@angular/core';
import { PlanningPageMode } from '@app/declarations';
import { Observable } from 'rxjs';

import { PlanningRowsService } from '../../services/planning-rows.service';

@Component({
  selector: 'app-colors-info',
  templateUrl: './colors-info.component.html',
  styleUrls: ['./colors-info.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ColorsInfoComponent {
  public isOpened: boolean = false;

  public readonly planningPageMode: typeof PlanningPageMode = PlanningPageMode;
  public readonly mode$: Observable<PlanningPageMode> = this.planningRowsService.mode$;

  constructor(private readonly planningRowsService: PlanningRowsService) {}

  public toggle(): void {
    this.isOpened = !this.isOpened;
  }
}
