import { ChangeDetectionStrategy, Component, EventEmitter, Input, Output, ViewEncapsulation } from '@angular/core';
import { AppLink, CurrentUserModel, LayoutAdditionalButton, LayoutError } from '@app/declarations';
import { LayoutLoaderService } from '@app/services';
import { LayoutErrorsService } from '@app/services/layout-errors.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LayoutComponent {
  @Output() public logoutClick: EventEmitter<void> = new EventEmitter<void>();

  @Input() public appLinks: AppLink[] = [];
  @Input() public additionalButtons: LayoutAdditionalButton[] = [];
  @Input() public currentUser: CurrentUserModel;

  public readonly isLoaderVisible$: Observable<boolean> = this.layoutLoaderService.isLoaderVisible$;
  public readonly error$: Observable<LayoutError> = this.layoutErrorsService.error$;

  constructor(
    private readonly layoutLoaderService: LayoutLoaderService,
    private readonly layoutErrorsService: LayoutErrorsService
  ) {}

  public logout(): void {
    this.logoutClick.emit();
  }
}
