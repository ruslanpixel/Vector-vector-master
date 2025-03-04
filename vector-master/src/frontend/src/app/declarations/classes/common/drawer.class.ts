import { Overlay, OverlayRef } from '@angular/cdk/overlay';
import { ComponentPortal, ComponentType, PortalInjector } from '@angular/cdk/portal';
import { Injector } from '@angular/core';
import { DRAWER_CONTAINER_DATA_TOKEN, DRAWER_DATA_TOKEN } from '@app/constants';
import { DrawerConfig, DrawerContainerData } from '@app/declarations/interfaces';
import { DrawerContainerComponent } from '@app/features/drawer/components/drawer-container/drawer-container.component';
import { Guid } from 'guid-typescript';

import { DrawerRef } from './drawer-ref.class';

export class Drawer<componentT, dataT> {
  private readonly id: string;

  private readonly overlayRef: OverlayRef = this.overlay.create({
    hasBackdrop: this.drawerConfig.hasBackdrop
  });

  private readonly drawerRef: DrawerRef = new DrawerRef(this.overlayRef);

  constructor(
    private readonly component: ComponentType<componentT>,
    private readonly drawerConfig: DrawerConfig<dataT>,
    private readonly overlay: Overlay,
    private readonly injector: Injector
  ) {
    this.id = Guid.create().toString();
    this.handleBackdropClick();
  }

  public open(): DrawerRef {
    this.overlayRef.attach(this.getComponentPortal());
    return this.drawerRef;
  }

  public getId(): string {
    return this.id;
  }

  private getComponentPortal(): ComponentPortal<DrawerContainerComponent<unknown>> {
    const portalInjector: PortalInjector = this.createDrawerContainerInjector();
    return new ComponentPortal(DrawerContainerComponent, null, portalInjector);
  }

  private createDrawerContainerInjector(): PortalInjector {
    const contentComponentPortal: ComponentPortal<componentT> = this.createDrawerContentComponentPortal();

    const drawerContainerData: DrawerContainerData<componentT> = {
      contentComponentPortal,
      float: this.drawerConfig.float
    };

    const injectionTokens: WeakMap<object, any> = new WeakMap();
    injectionTokens.set(DRAWER_CONTAINER_DATA_TOKEN, drawerContainerData);

    return new PortalInjector(this.injector, injectionTokens);
  }

  private createDrawerContentComponentPortal(): ComponentPortal<componentT> {
    const drawerContentInjector: PortalInjector = this.createDrawerContentInjector();
    return new ComponentPortal(this.component, null, drawerContentInjector);
  }

  private createDrawerContentInjector(): PortalInjector {
    const injectionTokens: WeakMap<object, any> = new WeakMap();

    injectionTokens.set(DrawerRef, this.drawerRef);
    injectionTokens.set(DRAWER_DATA_TOKEN, this.drawerConfig.data);
    return new PortalInjector(this.injector, injectionTokens);
  }

  private handleBackdropClick(): void {
    if (!this.drawerConfig.closeOnBackdropClick) {
      return;
    }
    this.overlayRef.backdropClick().subscribe(() => this.drawerRef.close());
  }
}
