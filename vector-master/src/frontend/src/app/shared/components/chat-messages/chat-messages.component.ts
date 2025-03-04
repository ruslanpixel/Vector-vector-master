import { AsyncPipe } from '@angular/common';
import {
  AfterViewChecked,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  Input,
  ViewEncapsulation
} from '@angular/core';
import { ChatMessage } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions';
import { CurrentUserState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-chat-messages',
  templateUrl: './chat-messages.component.html',
  styleUrls: ['./chat-messages.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [AsyncPipe]
})
export class ChatMessagesComponent implements AfterViewChecked {
  @Input() public messages: ChatMessage[];
  private inited: boolean = false;

  public readonly currentUserId$: Observable<string> = this.store.select(CurrentUserState.userId());

  constructor(private readonly store: Store, private readonly elementRef: ElementRef<HTMLElement>) {}

  public ngAfterViewChecked(): void {
    if (this.inited || isNullOrUndefined(this.messages)) {
      return;
    }
    this.scrollToBottom();
    this.inited = true;
  }

  public scrollToBottom(): void {
    requestAnimationFrame(() => {
      const element: HTMLElement = this.elementRef.nativeElement;
      const scrollYPx: number = element.scrollHeight - element.clientHeight;
      element.scroll(0, scrollYPx);
    });
  }
}
