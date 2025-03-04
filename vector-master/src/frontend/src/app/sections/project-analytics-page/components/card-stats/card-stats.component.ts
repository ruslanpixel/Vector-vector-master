import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-card-stats',
  templateUrl: './card-stats.component.html',
  styleUrls: ['./card-stats.component.scss']
})
export class CardStatsComponent {
  @Input()
  public title: string;

  @Input()
  public category: string;

  @Input()
  public titleColor: string;
}
