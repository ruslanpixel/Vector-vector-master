import { Component } from '@angular/core';
import { notNil } from '@app/functions/rxjs-operators/not-nil';
import { StageEconomicService } from '@app/sections/project-stage-page/services/stage-economic.service';
import { SelectedProjectService } from '@app/services/selected-project.service';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

@Component({
  selector: 'app-footer-stats',
  templateUrl: './footer-stats.component.html',
  styleUrls: ['./footer-stats.component.scss']
})
export class FooterStatsComponent {
  public readonly grossProfit$: Observable<number>;
  public readonly profitability$: Observable<number>;
  public readonly currency$: Observable<string>;

  constructor(
    private readonly stageEconomicService: StageEconomicService,
    private readonly selectedProjectService: SelectedProjectService
  ) {
    this.grossProfit$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(economicData => economicData.grossProfit),
      startWith(0)
    );

    this.profitability$ = this.stageEconomicService.economicData$.pipe(
      notNil(),
      map(economicData => economicData.profitability),
      startWith(0)
    );

    this.currency$ = this.selectedProjectService.currency$;
  }
}
