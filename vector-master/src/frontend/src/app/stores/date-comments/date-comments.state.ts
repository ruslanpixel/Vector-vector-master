import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import { DateCommentListModel, DateCommentModel } from '@app/declarations';
import { createFakeId, mapToVoid, tapError } from '@app/functions';
import { AlertService, DateCommentsRequestsService } from '@app/services';
import { Action, State, StateContext, Store } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { switchMap, take, tap } from 'rxjs/operators';

import { CurrentUserState } from '../current-user/current-user.state';
import { PlanningDataActions } from '../planning-data';
import { TaskDetailDatesActions } from '../task-detail-dates/task-detail-dates.actions';
import { DateCommentsActions } from './date-comments.actions';

@State<DateCommentListModel[]>({
  name: 'DateComments',
  defaults: null
})
@Injectable()
export class DateCommentsState {
  constructor(
    private readonly store: Store,
    private readonly dateCommentsRequestsService: DateCommentsRequestsService,
    private readonly alertService: AlertService
  ) {}

  @Action(DateCommentsActions.GetForDate)
  public getForDate(
    context: StateContext<DateCommentListModel[]>,
    actionPayload: DateCommentsActions.GetForDate
  ): Observable<void> {
    return this.dateCommentsRequestsService.getCommentsForDate(actionPayload.userTaskId, actionPayload.date).pipe(
      tap((comments: DateCommentListModel[]) => context.setState(comments)),
      mapToVoid()
    );
  }

  @Action(DateCommentsActions.CreateForDate)
  public createForDate(
    context: StateContext<DateCommentListModel[]>,
    actionPayload: DateCommentsActions.CreateForDate
  ): Observable<void> {
    const comments: DateCommentListModel[] = context.getState();
    const fakeId: string = createFakeId();

    return this.store.selectOnce(CurrentUserState.userId()).pipe(
      take(1),
      switchMap((currentUserId: string) => {
        const newComment: DateCommentListModel = {
          id: fakeId,
          text: actionPayload.createDateCommentData.text,
          createdById: currentUserId,
          createdDate: new Date()
        };
        const updatedComments: DateCommentListModel[] = [...comments, newComment];

        context.setState(updatedComments);
        context.dispatch(
          new TaskDetailDatesActions.SetCommentsCount(actionPayload.createDateCommentData.date, updatedComments.length)
        );
        context.dispatch(
          new PlanningDataActions.SetCommentsCount(
            actionPayload.taskId,
            actionPayload.createDateCommentData.userTaskId,
            actionPayload.createDateCommentData.date,
            updatedComments.length
          )
        );

        return this.dateCommentsRequestsService.createCommentForDate(actionPayload.createDateCommentData);
      }),
      tap((createdComment: DateCommentModel) => {
        const commentsWithFake: DateCommentListModel[] = context.getState();
        const commentsWithoutFake: DateCommentListModel[] = commentsWithFake.map((comment: DateCommentListModel) => {
          if (comment.id !== fakeId) {
            return comment;
          }
          return {
            ...comment,
            id: createdComment.id,
            createdDate: createdComment.createdDate
          };
        });
        context.setState(commentsWithoutFake);
      }),
      tapError(() => {
        context.setState(comments);
        context.dispatch(
          new TaskDetailDatesActions.SetCommentsCount(actionPayload.createDateCommentData.date, comments.length)
        );
        context.dispatch(
          new PlanningDataActions.SetCommentsCount(
            '',
            actionPayload.createDateCommentData.userTaskId,
            actionPayload.createDateCommentData.date,
            comments.length
          )
        );
        this.alertService.error('Не удалось добавить комментарий');
      }),
      mapToVoid()
    );
  }

  @Action(DateCommentsActions.Clear)
  public clear(context: StateContext<DateCommentListModel[]>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }
}
