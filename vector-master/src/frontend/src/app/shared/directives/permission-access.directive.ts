import { Directive, Input, OnInit, TemplateRef, ViewContainerRef } from '@angular/core';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';

@Directive({
  selector: '[appPermissionAccess]'
})
export class PermissionAccessDirective implements OnInit {
  @Input()
  public appPermissionAccess: string[];

  constructor(
    private readonly store: Store,
    private readonly viewContainer: ViewContainerRef,
    private readonly template: TemplateRef<unknown>
  ) {}

  public ngOnInit(): void {
    this.store
      .selectOnce(CurrentUserState.hasTargetPermission(...this.appPermissionAccess))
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
