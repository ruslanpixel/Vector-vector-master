import { Directive, Input, OnInit, TemplateRef, ViewContainerRef } from '@angular/core';
import { PermissionGroupName } from '@app/declarations';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { first } from 'rxjs/operators';

@Directive({
  selector: '[appPermissionGroupAccess]'
})
export class PermissionGroupAccessDirective implements OnInit {
  @Input()
  public appPermissionGroupAccess: PermissionGroupName;

  constructor(
    private readonly store: Store,
    private readonly viewContainer: ViewContainerRef,
    private readonly template: TemplateRef<unknown>
  ) {}

  public ngOnInit(): void {
    this.store
      .select(CurrentUserState.isPermissionGroupAvailable(this.appPermissionGroupAccess))

      .pipe(first())
      .subscribe((hasPermissions: boolean) => this.transformView(hasPermissions));
  }

  private transformView(hasPermissions: boolean): void {
    if (hasPermissions) {
      this.viewContainer.createEmbeddedView(this.template);
      return;
    }

    this.viewContainer.clear();
  }
}
