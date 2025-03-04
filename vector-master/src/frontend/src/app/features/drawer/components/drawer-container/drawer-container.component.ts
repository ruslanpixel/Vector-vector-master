import { animate, state, style, transition, trigger } from '@angular/animations';
import { ComponentPortal } from '@angular/cdk/portal';
import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { DRAWER_ANIMATION_TIME_MS } from '@app/constants';
import { DRAWER_CONTAINER_DATA_TOKEN } from '@app/constants/tokens';
import { DrawerContainerData } from '@app/declarations';

const ANIMATION: string = `${DRAWER_ANIMATION_TIME_MS}ms cubic-bezier(0.25, 0.8, 0.25, 1)`;

@Component({
  selector: 'app-drawer-container',
  templateUrl: './drawer-container.component.html',
  styleUrls: ['./drawer-container.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  animations: [
    trigger('drawerLeftExpanded', [
      state('void', style({ left: '-100%', opacity: 0 })),
      state('enter', style({ left: '0', opacity: 1 })),
      state('leave', style({ left: '-100%', opacity: 0 })),
      transition('* => *', animate(ANIMATION))
    ]),
    trigger('drawerRightExpanded', [
      state('void', style({ right: '-100%', opacity: 0 })),
      state('enter', style({ right: '0', opacity: 1 })),
      state('leave', style({ right: '-100%', opacity: 0 })),
      transition('* => *', animate(ANIMATION))
    ])
  ]
})
export class DrawerContainerComponent<componentT> {
  public animationState: 'void' | 'enter' | 'leave' = 'enter';

  public get float(): 'left' | 'right' {
    return this.componentData.float;
  }

  public get componentPortal(): ComponentPortal<componentT> {
    return this.componentData.contentComponentPortal;
  }

  constructor(@Inject(DRAWER_CONTAINER_DATA_TOKEN) private readonly componentData: DrawerContainerData<componentT>) {}
}
