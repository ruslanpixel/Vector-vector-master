import { animate, state, style, transition, trigger } from '@angular/animations';
import { ComponentPortal } from '@angular/cdk/portal';
import { ChangeDetectionStrategy, Component, Inject, ViewEncapsulation } from '@angular/core';
import { DRAWER_ANIMATION_TIME_MS, TOAST_CONTAINER_DATA_TOKEN } from '@app/constants';
import { ToastContainerData } from '@app/declarations';

const ANIMATION: string = `${DRAWER_ANIMATION_TIME_MS}ms cubic-bezier(0.25, 0.8, 0.25, 1)`;

@Component({
  selector: 'app-toast-container',
  templateUrl: './toast-container.component.html',
  styleUrls: ['./toast-container.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  animations: [
    trigger('toastExpanded', [
      state('void', style({ transform: 'scale(0.7)', opacity: 0 })),
      state('enter', style({ transform: 'scale(1)', opacity: 1 })),
      state('leave', style({ transform: 'scale(0.7)', opacity: 0 })),
      transition('* => *', animate(ANIMATION))
    ])
  ]
})
export class ToastContainerComponent<componentT> {
  public animationState: 'void' | 'enter' | 'leave' = 'enter';

  public get componentPortal(): ComponentPortal<componentT> {
    return this.componentData.contentComponentPortal;
  }

  constructor(@Inject(TOAST_CONTAINER_DATA_TOKEN) private readonly componentData: ToastContainerData<componentT>) {}
}
