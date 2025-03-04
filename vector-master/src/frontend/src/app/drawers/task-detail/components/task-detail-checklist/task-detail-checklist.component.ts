import { AfterViewChecked, Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';
import { FormControl } from '@angular/forms';
import { checklistRoleToUserRoleMap, userRoleToChecklistRoleMap } from '@app/constants/checklist-role-map.const';
import {
  ChecklistComment,
  ChecklistCommentAttachment,
  ChecklistIterationCheck,
  ChecklistIterationCheckStatus,
  ChecklistIterationModel,
  ChecklistIterationShortModel,
  ChecklistIterationStatus,
  ChecklistRole,
  ChecklistServiceCommentContentModel,
  CurrentUserRoleModel,
  Reducer,
  TaskStatus,
  UserRole,
  UserShortModel,
  ValuePair
} from '@app/declarations';
import { TaskDetailService } from '@app/drawers/task-detail/services/task-detail.service';
import { getFormattedTranslationKey, isNull, isNullOrUndefined } from '@app/functions';
import { requestWrapper } from '@app/functions/rxjs-operators/request-wrapper';
import { AlertService } from '@app/services';
import { AttachmentsRequestsService } from '@app/services/requests/attachments-requests.service';
import { ChecklistIterationCommentsRequestsService } from '@app/services/requests/checklist-iteration-comments-requests.service';
import { ChecklistIterationsRequestsService } from '@app/services/requests/checklist-iterations-requests.service';
import { FormattedDatePipe } from '@app/shared/pipes/formatted-date.pipe';
import { CurrentUserState, UsersState } from '@app/stores';
import { HttpError } from '@aspnet/signalr';
import { TranslatePipe } from '@ngx-translate/core';
import { Store } from '@ngxs/store';
import { Guid } from 'guid-typescript';
import { BehaviorSubject, combineLatest, concat, forkJoin, from, merge, Observable, of, Subject, zip } from 'rxjs';
import {
  catchError,
  first,
  map,
  mergeMap,
  scan,
  shareReplay,
  startWith,
  switchMap,
  takeUntil,
  tap,
  withLatestFrom
} from 'rxjs/operators';

interface ChecklistRow {
  index: number;
  values: boolean[];
  text: string;
}

interface Comment extends ChecklistComment {
  createdBy: UserShortModel;
  isMy: boolean;
}

const UNABLE_TO_SET_CHECKBOX: string = 'Невозможно принять этап проверки';

@Component({
  selector: 'app-task-detail-checklist',
  templateUrl: './task-detail-checklist.component.html',
  styleUrls: ['./task-detail-checklist.component.scss'],
  providers: [TranslatePipe]
})
export class TaskDetailChecklistComponent implements OnDestroy, AfterViewChecked {
  public readonly isLoading$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly iterations$: Observable<ValuePair[]>;
  public readonly currentIteration$: Observable<ChecklistIterationModel>;
  public readonly currentInspectorRole$: Observable<ChecklistRole>;
  public readonly currentInspectorRoleName$: Observable<string>;
  public readonly currentIterationStatusIsFinished$: Observable<boolean>;
  public readonly checklist$: Observable<ChecklistRow[]>;
  public readonly checklistIsEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly checklistHeader$: Observable<string[]>;
  public readonly comments$: Observable<Comment[]>;
  public readonly commentsIsEmpty$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(true);
  public readonly isInspector$: Observable<boolean>;
  public readonly canEdit$: Observable<boolean>;
  public readonly dropAreaIsVisible$: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);

  public readonly canApprove$: Observable<boolean>;
  public readonly canDecline$: Observable<boolean>;
  public readonly defaultEditorValue: string = '{"ops":[{"insert":"\\n"}]}';

  public currentEditableCommentId$: BehaviorSubject<string | null> = new BehaviorSubject<string | null>(null);
  public isCommentEditMode$: Observable<boolean> = this.currentEditableCommentId$.pipe(map(id => id !== null));

  public currentFilesUploadCommentId$: BehaviorSubject<string | null> = new BehaviorSubject<string | null>(null);
  public isFilesUploadMode$: Observable<boolean> = this.currentFilesUploadCommentId$.pipe(map(id => id !== null));

  public iterationSelector: FormControl = new FormControl();

  public editor: FormControl = new FormControl(this.defaultEditorValue);
  public invalidEditor$: Observable<boolean>;

  @ViewChild('comments', { static: false })
  public commentsContainer: ElementRef;

  private readonly unsubscribe$: Subject<void>;
  private readonly currentIterationActions$: Subject<Reducer<ChecklistIterationModel>>;

  private readonly checklistUserRoles: string[] = [UserRole.teamleader, UserRole.projectManager];
  private readonly maxFileSize: number = 1024 * 1024 * 100;
  private readonly defaultServiceCommentText: string = 'Задача изменилась';

  private readonly iterationsStorage: ChecklistIterationModel[] = [];
  private shouldScrollBottom: boolean = false;

  private readonly users$: Observable<UserShortModel[]> = this.store.select(UsersState);

  constructor(
    private readonly taskDetailService: TaskDetailService,
    private readonly checklistIterationsRequestsService: ChecklistIterationsRequestsService,
    private readonly checklistIterationCommentsRequestsService: ChecklistIterationCommentsRequestsService,
    private readonly attachmentsRequestsService: AttachmentsRequestsService,
    private readonly alertService: AlertService,
    private readonly store: Store,
    private readonly translatePipe: TranslatePipe
  ) {
    this.unsubscribe$ = new Subject<void>();
    this.currentIterationActions$ = new Subject<Reducer<ChecklistIterationModel>>();

    const currentIterationOriginal$: Observable<Reducer<
      ChecklistIterationModel
    >> = this.iterationSelector.valueChanges.pipe(
      tap(() => this.isLoading$.next(true)),
      switchMap((iterationId: string) => requestWrapper(this.getIteration(iterationId))),
      tap(() => this.isLoading$.next(false)),
      map(iteration => {
        return (): ChecklistIterationModel => iteration;
      }),
      takeUntil(this.unsubscribe$)
    );

    this.currentIteration$ = merge(currentIterationOriginal$, this.currentIterationActions$).pipe(
      scan(
        (storage: ChecklistIterationModel, reducer: Reducer<ChecklistIterationModel>): ChecklistIterationModel =>
          reducer(storage),
        undefined
      ),
      shareReplay(1)
    );

    this.currentIterationStatusIsFinished$ = this.currentIteration$.pipe(
      map(iteration => iteration.activeStatus === 'Finished')
    );

    this.iterations$ = this.taskDetailService.checklistIterations$.pipe(
      tap(() => this.isLoading$.next(true)),
      map(iterations => iterations.map((iteration, index) => this.getIterationValuePair(iteration, index))),
      takeUntil(this.unsubscribe$),
      shareReplay(1)
    );

    this.iterations$
      .pipe(takeUntil(this.unsubscribe$))
      .subscribe(iterations => this.iterationSelector.setValue(iterations[iterations.length - 1].id));

    this.currentInspectorRole$ = this.currentIteration$.pipe(
      map(iteration => iteration.currentInspectorRole),
      shareReplay(1)
    );

    this.currentInspectorRoleName$ = this.currentInspectorRole$.pipe(
      map(currentIterationRole =>
        isNullOrUndefined(currentIterationRole) ? null : this.getChecklistRoleTranslate(currentIterationRole)
      )
    );

    this.isInspector$ = from(this.checklistUserRoles).pipe(
      mergeMap((role: UserRole) => this.store.select(CurrentUserState.hasTargetRole(role))),
      first(hasPermission => hasPermission, false),
      shareReplay(1)
    );

    this.canEdit$ = combineLatest([
      this.currentIteration$,
      this.isInspector$,
      this.store.select(CurrentUserState.roles())
    ]).pipe(
      map(([iteration, isInspector, userRoles]) => {
        const hasTargetRoles: boolean = userRoles.some(
          (userRole: CurrentUserRoleModel) =>
            userRole.name === checklistRoleToUserRoleMap.get(iteration.currentInspectorRole)
        );

        return (
          this.taskDetailService.canGlobalEdit && iteration.activeStatus === 'Actived' && isInspector && hasTargetRoles
        );
      })
    );

    this.checklist$ = combineLatest([
      this.currentIteration$,
      this.isInspector$,
      this.store.select(CurrentUserState.roles())
    ]).pipe(
      map(([iteration, isInspector, userRoles]) => {
        const checklistRows: ChecklistRow[] = [];
        if (isInspector && iteration.activeStatus === 'Actived') {
          let currentInspectorIndex: number;
          const hasTargetRoles: boolean = userRoles.some(
            (userRole: CurrentUserRoleModel) =>
              userRole.name === checklistRoleToUserRoleMap.get(iteration.currentInspectorRole)
          );
          if (hasTargetRoles) {
            currentInspectorIndex = iteration.checkList.inspectorOrder.indexOf(iteration.currentInspectorRole);
          } else {
            const role: CurrentUserRoleModel = userRoles.find(userRole =>
              this.checklistUserRoles.includes(userRole.name)
            );
            const checklistRole: ChecklistRole = userRoleToChecklistRoleMap.get(role.name);
            currentInspectorIndex = iteration.checkList.inspectorOrder.indexOf(checklistRole);
          }
          const currentInspectorValues: ChecklistIterationCheck = iteration.checks[currentInspectorIndex];
          iteration.checkList.items.forEach((checklistitem, checklistitemIndex) => {
            if (checklistitem.inspectors[currentInspectorIndex]) {
              checklistRows.push({
                text: checklistitem.name,
                index: checklistitemIndex,
                values: [currentInspectorValues.items[checklistitemIndex]]
              });
            }
          });
        } else {
          iteration.checkList.items.forEach((checklistitem, checklistitemIndex) => {
            const values: boolean[] = [];
            iteration.checkList.inspectorOrder.forEach((_, inspectorIndex) => {
              const isVisible: boolean = checklistitem.inspectors[inspectorIndex];
              values.push(isVisible ? iteration.checks[inspectorIndex].items[checklistitemIndex] : null);
            });
            if (values.filter(value => value !== null).length > 0) {
              checklistRows.push({
                text: checklistitem.name,
                index: checklistitemIndex,
                values
              });
            }
          });
        }
        return checklistRows;
      }),
      tap(cheklist => this.checklistIsEmpty$.next(cheklist.length === 0)),
      shareReplay(1)
    );

    this.checklistHeader$ = this.currentIteration$.pipe(
      takeUntil(this.unsubscribe$),
      map(iteration => {
        const inspectors: string[] = [];
        for (const inspector of iteration.checkList.inspectorOrder) {
          inspectors.push(this.getChecklistRoleTranslate(inspector));
        }
        return inspectors;
      })
    );

    this.comments$ = this.currentIteration$.pipe(
      withLatestFrom(this.store.select(CurrentUserState.userId()), this.users$),
      map(([iteration, currentUserId, users]) => {
        return iteration.comments.map(item => {
          const attachments: ChecklistCommentAttachment[] = item.attachments.map(attachment => {
            const uploaded: boolean = isNull(attachment.uploaded) ? true : attachment.uploaded;
            return { ...attachment, uploaded };
          });

          const comment: Comment = {
            ...item,
            createdBy: users.find(user => user.id === item.createdById),
            isMy: item.createdById === currentUserId,
            attachments
          };

          if (comment.isService) {
            comment.text = this.parseServiceCommentText(comment.text);
          }

          return comment;
        });
      }),
      tap(comments => this.commentsIsEmpty$.next(comments.length === 0)),
      shareReplay(1)
    );

    const actionsData$: Observable<[number, number, number]> = zip(
      this.currentInspectorRole$,
      this.checklist$,
      this.comments$
    ).pipe(
      map(([currentInspectorRole, checklist, comments]) => {
        const myComments: Comment[] = comments.filter(
          comment => comment.createdByCheckingRole === currentInspectorRole
        );
        const uncheckedItems: ChecklistRow[] = checklist.filter(item => !item.values[0]);
        return [myComments.length, uncheckedItems.length, checklist.length] as [number, number, number];
      }),
      shareReplay(1)
    );
    this.canApprove$ = actionsData$.pipe(
      map(([commentsCount, uncheckedItems]) => commentsCount === 0 && uncheckedItems === 0)
    );
    this.canDecline$ = actionsData$.pipe(
      map(
        ([commentsCount, uncheckedItems, checklistItems]) =>
          commentsCount > 0 && (checklistItems === 0 || uncheckedItems > 0)
      )
    );

    this.invalidEditor$ = this.editor.valueChanges.pipe(
      takeUntil(this.unsubscribe$),
      startWith(false),
      map(value => !value || value === this.defaultEditorValue)
    );
  }

  public ngOnDestroy(): void {
    this.unsubscribe$.next();
    this.unsubscribe$.complete();
  }

  public ngAfterViewChecked(): void {
    if (this.shouldScrollBottom) {
      const element: HTMLDivElement = this.commentsContainer.nativeElement as HTMLDivElement;
      element.scrollTo({
        behavior: 'auto',
        top: element.scrollHeight
      });
      this.shouldScrollBottom = false;
    }
  }

  public approve(): void {
    this.setIterationInspector(ChecklistIterationCheckStatus.Approve);
  }

  public decline(): void {
    this.setIterationInspector(ChecklistIterationCheckStatus.Decline);
  }

  public setChecklistItemState(index: number, value: boolean): void {
    this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
      const currentInspectorIndex: number = storage.checkList.inspectorOrder.indexOf(storage.currentInspectorRole);
      storage.checks[currentInspectorIndex].items[index] = value;
      return storage;
    });
    this.currentIteration$
      .pipe(
        first(),
        switchMap(iteration => this.checklistIterationsRequestsService.postChecklistItem(iteration.id, index, value))
      )
      .subscribe({
        error: (): void => {
          this.alertService.error(UNABLE_TO_SET_CHECKBOX);
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            const currentInspectorIndex: number = storage.checkList.inspectorOrder.indexOf(
              storage.currentInspectorRole
            );
            storage.checks[currentInspectorIndex].items[index] = !value;
            return storage;
          });
        }
      });
  }

  public sendComment(): void {
    const text: string = this.editor.value as string;
    this.editor.setValue('');
    const fakeGuid: string = Guid.create().toString();

    forkJoin([this.currentIteration$.pipe(first()), this.store.selectOnce(CurrentUserState.userId())])
      .pipe(
        switchMap(([currentIteration, currentUserId]) => {
          const comment: ChecklistComment = {
            id: fakeGuid,
            createdById: currentUserId,
            text,
            createdByCheckingRole: currentIteration.currentInspectorRole,
            attachments: [],
            isService: false
          };
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments = [...storage.comments, comment];
            return storage;
          });

          return this.checklistIterationCommentsRequestsService.post(currentIteration.id, text);
        })
      )
      .subscribe({
        next: (serverComment: ChecklistComment): void => {
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            const comment: ChecklistComment = storage.comments.find(item => item.id === fakeGuid);
            comment.id = serverComment.id;
            return storage;
          });
        },
        error: (): void => {
          this.alertService.error('Не удалось добавить замечание');
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments.filter(item => item.id !== fakeGuid);
            return storage;
          });
        }
      });
  }

  public editComment(commentId: string): void {
    this.comments$.pipe(first()).subscribe(comments => {
      const comment: Comment = comments.find(item => item.id === commentId);

      this.currentEditableCommentId$.next(commentId);
      this.editor.setValue(comment.text);
    });
  }

  public cancelEditingComment(): void {
    this.currentEditableCommentId$.next(null);
    this.editor.setValue('');
  }

  public saveComment(): void {
    this.currentEditableCommentId$
      .pipe(
        first(),
        switchMap(commentId => {
          const text: string = this.editor.value as string;
          let savedText: string = '';
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments.map(item => {
              if (item.id === commentId) {
                savedText = item.text;
                item.text = text;
              }
              return item;
            });
            return storage;
          });
          this.currentEditableCommentId$.next(null);
          this.editor.setValue('');

          return this.checklistIterationCommentsRequestsService.put(commentId, text).pipe(
            catchError((error: HttpError) => {
              this.currentEditableCommentId$.next(commentId);
              this.editor.setValue(text);
              this.alertService.error('Не удалось изменить замечание');
              this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
                storage.comments.map(item => {
                  if (item.id === commentId) {
                    item.text = savedText;
                  }
                  return item;
                });
                return storage;
              });
              return of(error);
            })
          );
        })
      )
      .subscribe();
  }

  public deleteComment(commentId: string): void {
    this.comments$
      .pipe(
        first(),
        switchMap(comments => {
          const savedComments: Comment[] = comments.slice();
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments = storage.comments.filter(item => item.id !== commentId);
            return storage;
          });
          return this.checklistIterationCommentsRequestsService.delete(commentId).pipe(
            catchError((error: HttpError) => {
              this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
                storage.comments = savedComments;
                return storage;
              });
              return of(error);
            })
          );
        })
      )
      .subscribe();
  }

  public uploadFiles(commentId: string): void {
    this.currentFilesUploadCommentId$.next(commentId);
  }

  public cancelFileUploading(): void {
    this.currentFilesUploadCommentId$.next(null);
  }

  public droppedHandler(files: FileList): void {
    this.currentFilesUploadCommentId$
      .pipe(
        first(),
        switchMap(commentId => {
          const requests: Observable<ChecklistCommentAttachment>[] = [];
          const attachments: ChecklistCommentAttachment[] = [];
          for (let fileIndex: number = 0; fileIndex < files.length; fileIndex++) {
            const fakeId: string = Guid.create().toString();
            const file: File = files.item(fileIndex);

            if (file.size > this.maxFileSize) {
              throw new Error(`Размер файла "${file.name}" превышает 100 MB`);
            }

            const attachment: ChecklistCommentAttachment = {
              id: fakeId,
              name: file.name,
              size: file.size,
              contentType: file.type,
              uploaded: false
            };
            attachments.push(attachment);
            const request: Observable<ChecklistCommentAttachment> = this.checklistIterationCommentsRequestsService
              .postUploadAttachment(commentId, file)
              .pipe(
                catchError(() => {
                  throw 'Не удалось загрузить файлы' as string;
                }),
                map(serverAttachment => {
                  this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
                    storage.comments = storage.comments.map(comment => {
                      if (comment.id === commentId) {
                        comment.attachments = comment.attachments.map(commentAttachment => {
                          if (commentAttachment.id === fakeId) {
                            commentAttachment = serverAttachment;
                          }
                          return commentAttachment;
                        });
                      }
                      return comment;
                    });
                    return storage;
                  });
                  return serverAttachment;
                })
              );
            requests.push(request);
          }
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments = storage.comments.map(comment => {
              if (comment.id === commentId) {
                comment.attachments = [...comment.attachments, ...attachments];
              }
              return comment;
            });
            return storage;
          });
          this.cancelFileUploading();

          return concat(...requests).pipe(
            catchError((message: string) => {
              const attachmentsFakeIds: string[] = attachments.map(attachment => attachment.id);
              this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
                storage.comments = storage.comments.map(comment => {
                  if (comment.id === commentId) {
                    comment.attachments = comment.attachments.filter(
                      attachment => !attachmentsFakeIds.includes(attachment.id)
                    );
                  }
                  return comment;
                });
                return storage;
              });
              this.uploadFiles(commentId);
              throw message;
            })
          );
        })
      )
      .subscribe({
        error: (message: string): void => {
          this.alertService.error(message);
        }
      });
  }

  public deleteAttachment(attachmentId: string): void {
    forkJoin([this.currentFilesUploadCommentId$.pipe(first()), this.currentIteration$.pipe(first())])
      .pipe(
        switchMap(([commentId, iteration]) => {
          const savedComment: ChecklistComment = { ...iteration.comments.find(comment => commentId === comment.id) };
          this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
            storage.comments = storage.comments.map(comment => {
              if (comment.id === commentId) {
                comment.attachments = comment.attachments.filter(attachment => attachment.id !== attachmentId);
              }
              return comment;
            });
            return storage;
          });

          return this.checklistIterationCommentsRequestsService.deleteAttachment(commentId, attachmentId).pipe(
            catchError(() => {
              this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
                storage.comments = storage.comments.map(comment => {
                  if (comment.id === commentId) {
                    comment = savedComment;
                  }
                  return comment;
                });
                return storage;
              });
              throw 'Не удалось удалить файл' as string;
            })
          );
        })
      )
      .subscribe({
        error: (message: string): void => {
          this.alertService.error(message);
        }
      });
  }

  public downloadAttachment(attachment: ChecklistCommentAttachment): void {
    this.attachmentsRequestsService.download(attachment.id).subscribe({
      next: (linkHref: string): void => {
        const link: HTMLAnchorElement = document.createElement('a');
        link.href = linkHref;
        link.download = attachment.name;
        link.click();
      }
    });
  }

  private getChecklistRoleTranslate(checklistRole: ChecklistRole): string {
    return this.translatePipe.transform(getFormattedTranslationKey(`CHECKLIST_ROLE.${checklistRole}`));
  }

  private getIterationValuePair(iteration: ChecklistIterationShortModel, index: number): ValuePair {
    const formattedDatePipe: FormattedDatePipe = new FormattedDatePipe('ru');
    let value: string = `Итерация ${index + 1} с ${formattedDatePipe.transform(iteration.dateRange.start)}`;
    if (!isNullOrUndefined(iteration.dateRange.end)) {
      value += ` по ${formattedDatePipe.transform(iteration.dateRange.end)}`;
    }
    return {
      id: iteration.id,
      value
    };
  }

  private getIteration(iterationId: string): Observable<ChecklistIterationModel> {
    const iteration: ChecklistIterationModel = this.iterationsStorage.find(item => item.id === iterationId);
    if (!isNullOrUndefined(iteration)) {
      return of(iteration);
    } else {
      return this.checklistIterationsRequestsService
        .get(iterationId)
        .pipe(tap(serverIteration => this.iterationsStorage.push(serverIteration)));
    }
  }

  private setIterationInspector(status: ChecklistIterationCheckStatus): void {
    this.currentIteration$
      .pipe(
        first(),
        switchMap(iteration => this.checklistIterationsRequestsService.postApproving(iteration.id, status))
      )
      .subscribe(() => this.setNextIterationInspector(status));
  }

  private setNextIterationInspector(status: ChecklistIterationCheckStatus): void {
    this.currentIterationActions$.next((storage: ChecklistIterationModel) => {
      const currentInspectorIndex: number = storage.checkList.inspectorOrder.indexOf(storage.currentInspectorRole);
      storage.checks[currentInspectorIndex].status = status;
      if (currentInspectorIndex < storage.checkList.inspectorOrder.length - 1) {
        storage.currentInspectorRole = storage.checkList.inspectorOrder[currentInspectorIndex + 1];
      } else {
        storage.currentInspectorRole = null;
        storage.activeStatus = ChecklistIterationStatus.Finished;
        let taskStatus: TaskStatus = TaskStatus.Done;
        for (const check of storage.checks) {
          if (check.status !== ChecklistIterationCheckStatus.Approve) {
            taskStatus = TaskStatus.Decline;
            break;
          }
        }
        this.taskDetailService.setStatusFromChecklist(taskStatus);
      }
      return storage;
    });
  }

  private parseServiceCommentText(json: string): string {
    try {
      const commentContent: ChecklistServiceCommentContentModel = JSON.parse(
        json
      ) as ChecklistServiceCommentContentModel;
      return this.translatePipe.transform(
        getFormattedTranslationKey(`CHECKLIST_SERVICE_COMMENT_TYPE.${commentContent.type}`)
      );
    } catch {
      return this.defaultServiceCommentText;
    }
  }
}
