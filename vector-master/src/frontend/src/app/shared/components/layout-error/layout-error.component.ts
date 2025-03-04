import { ChangeDetectionStrategy, Component, Input, ViewEncapsulation } from '@angular/core';
import { LayoutError } from '@app/declarations';

@Component({
  selector: 'app-layout-error',
  templateUrl: './layout-error.component.html',
  styleUrls: ['./layout-error.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LayoutErrorComponent {
  @Input() public error: LayoutError;
}
