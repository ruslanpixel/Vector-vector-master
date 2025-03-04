import { ChangeDetectionStrategy, Component, Inject, OnDestroy, ViewChild, ViewEncapsulation } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MODAL_DATA_TOKEN } from '@app/constants';
import {
  ChatMessage,
  CreateDateCommentModel,
  DateCommentListModel,
  TaskDateCommentsModalData
} from '@app/declarations';
import { ModalRef } from '@app/declarations/classes/common';
import { filterNotNil, isNullOrUndefined, sortByProperty } from '@app/functions';
import { ChatMessagesComponent } from '@app/shared/components/chat-messages/chat-messages.component';
import { DateCommentsActions, DateCommentsState } from '@app/stores';
import { Store } from '@ngxs/store';
import { Observable } from 'rxjs';
import { map, shareReplay } from 'rxjs/operators';

@Component({
  selector: 'app-task-date-comments-modal',
  templateUrl: './task-date-comments-modal.component.html',
  styleUrls: ['./task-date-comments-modal.component.scss'],
  encapsulation: ViewEncapsulation.Emulated,
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class TaskDateCommentsModalComponent implements OnDestroy {
  @ViewChild(ChatMessagesComponent) public chatMessages: ChatMessagesComponent;

  private readonly dateComments$: Observable<DateCommentListModel[]> = this.store
    .select<DateCommentListModel[]>(DateCommentsState)
    .pipe(shareReplay(1));

  public isLoading$: Observable<boolean> = this.dateComments$.pipe(
    map((comments: DateCommentListModel[]) => isNullOrUndefined(comments))
  );

  public readonly chatMessages$: Observable<ChatMessage[]> = this.dateComments$.pipe(
    filterNotNil(),
    map(
      (comments: DateCommentListModel[]) =>
        comments.map((comment: DateCommentListModel) => ({
          id: comment.id,
          text: comment.text,
          createdDate: comment.createdDate,
          createdById: comment.createdById
        })),
      map((chatMessages: ChatMessage[]) => sortByProperty(chatMessages, ['createdDate']))
    )
  );

  public readonly isEmpty$: Observable<boolean> = this.chatMessages$.pipe(
    map((chatMessages: ChatMessage[]) => Object.is(chatMessages.length, 0))
  );

  public textControl: FormControl = new FormControl('');

  constructor(
    @Inject(MODAL_DATA_TOKEN) public readonly data: TaskDateCommentsModalData,
    private readonly modalRef: ModalRef<string>,
    private readonly store: Store
  ) {
    this.store.dispatch(new DateCommentsActions.GetForDate(this.data.userTaskId, this.data.date));
  }

  public ngOnDestroy(): void {
    this.store.dispatch(new DateCommentsActions.Clear());
  }

  public close(): void {
    this.modalRef.close();
  }

  public addComment(event: Event): void {
    event.preventDefault();
    const text: string = this.textControl.value;
    if (text.trim() === '') {
      return;
    }

    const createDateCommentData: CreateDateCommentModel = {
      userTaskId: this.data.userTaskId,
      date: this.data.date,
      text
    };
    this.store.dispatch(new DateCommentsActions.CreateForDate(this.data.taskId, createDateCommentData));

    this.textControl.setValue('');
    this.chatMessages.scrollToBottom();
  }
}
