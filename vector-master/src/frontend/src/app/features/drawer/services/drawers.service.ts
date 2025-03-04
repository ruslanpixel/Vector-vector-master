import { Overlay } from '@angular/cdk/overlay';
import { ComponentType } from '@angular/cdk/portal';
import { Injectable, Injector } from '@angular/core';
import { DrawerConfig } from '@app/declarations';
import { DrawerRef } from '@app/declarations/classes/common';
import { Drawer } from '@app/declarations/classes/common/drawer.class';

@Injectable({
  providedIn: 'root'
})
export class DrawersService {
  private readonly drawerRefs: Map<string, DrawerRef> = new Map();

  public get openedDrawersExists(): boolean {
    return this.drawerRefs.size > 0;
  }

  constructor(private readonly overlay: Overlay, private readonly injector: Injector) {}

  public open<componentT, dataT>(component: ComponentType<componentT>, drawerConfig: DrawerConfig<dataT>): void {
    const drawer: Drawer<componentT, dataT> = new Drawer(component, drawerConfig, this.overlay, this.injector);

    const drawerRef: DrawerRef = drawer.open();
    this.drawerRefs.set(drawer.getId(), drawerRef);

    drawerRef.closed$.subscribe(() => this.drawerRefs.delete(drawer.getId()));
  }

  public closeAll(): void {
    this.drawerRefs.forEach((drawerRef: DrawerRef) => drawerRef.close());
  }
}
