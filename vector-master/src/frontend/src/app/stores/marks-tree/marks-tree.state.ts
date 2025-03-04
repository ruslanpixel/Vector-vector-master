import { Injectable } from '@angular/core';
import { VOID } from '@app/constants';
import {
  FolderModel,
  FolderTreeModel,
  MarkModel,
  MarkTreeModel,
  PartMarkModel,
  PartMarkNodeModel
} from '@app/declarations';
import { createFakeId, isNullOrUndefined, mapToVoid, tapError } from '@app/functions';
import { AlertService, FoldersRequestsService, MarksRequestsService } from '@app/services';
import { Action, createSelector, State, StateContext } from '@ngxs/store';
import { Observable, of } from 'rxjs';
import { tap } from 'rxjs/operators';

import { MarksTreeActions } from './marks-tree.actions';

@State<FolderTreeModel[]>({
  name: 'MarksTree',
  defaults: null
})
@Injectable()
export class MarksTreeState {
  constructor(
    private readonly foldersRequestsService: FoldersRequestsService,
    private readonly alertService: AlertService,
    private readonly marksRequestsService: MarksRequestsService
  ) {}

  @Action(MarksTreeActions.Get)
  public get(context: StateContext<FolderTreeModel[]>): Observable<void> {
    return this.foldersRequestsService.getTree().pipe(
      tap((folders: FolderTreeModel[]) => context.setState(folders)),
      mapToVoid()
    );
  }

  @Action(MarksTreeActions.AddFolder)
  public addFolder(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.AddFolder
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();

    const fakeId: string = createFakeId();

    const newFolder: FolderTreeModel = {
      id: fakeId,
      name: actionPayload.folderName,
      children: [],
      marks: []
    };

    const updatedTree: FolderTreeModel[] = isNullOrUndefined(actionPayload.parentFolderId)
      ? [...marksTree, newFolder]
      : MarksTreeState.addFolder(marksTree, newFolder, actionPayload.parentFolderId);
    context.setState(updatedTree);

    const postFolder: FolderModel = {
      name: actionPayload.folderName,
      parentId: actionPayload.parentFolderId,
      id: fakeId
    };
    return this.foldersRequestsService.post(postFolder).pipe(
      tapError(() => {
        this.alertService.error('Не удалось создать папку');
        context.setState(marksTree);
      }),
      tap((backendFolder: FolderModel) => {
        const folderWithoutFakeId: Partial<FolderTreeModel> = {
          id: backendFolder.id
        };
        const updatedTreeWithoutFakeIds: FolderTreeModel[] = MarksTreeState.updateFolder(
          updatedTree,
          folderWithoutFakeId,
          fakeId
        );
        context.setState(updatedTreeWithoutFakeIds);
      }),
      mapToVoid()
    );
  }

  @Action(MarksTreeActions.UpdateFolder)
  public updateFolder(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.UpdateFolder
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();

    const updatedName: Partial<FolderTreeModel> = {
      name: actionPayload.updatedData.name
    };
    const updatedTree: FolderTreeModel[] = MarksTreeState.updateFolder(marksTree, updatedName, actionPayload.folderId);
    context.setState(updatedTree);

    return this.foldersRequestsService.put(actionPayload.updatedData).pipe(
      tapError(() => {
        this.alertService.error('Не удалось изменить папку');
        context.setState(marksTree);
      }),
      mapToVoid()
    );
  }

  @Action(MarksTreeActions.DeleteFolder)
  public deleteFolder(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.DeleteFolder
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();

    const updatedTree: FolderTreeModel[] = MarksTreeState.deleteFolder(marksTree, actionPayload.folderId);
    context.setState(updatedTree);

    return this.foldersRequestsService.delete(actionPayload.folderId).pipe(
      tapError(() => {
        this.alertService.error('Не удалось удалить папку');
        context.setState(marksTree);
      }),
      mapToVoid()
    );
  }

  @Action(MarksTreeActions.AddMark)
  public addMark(context: StateContext<FolderTreeModel[]>, actionPayload: MarksTreeActions.AddMark): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const newMark: MarkTreeModel = {
      ...actionPayload.mark,
      parts: [],
      tasksCount: 0,
      templateTasksCount: 0,
      stageMarksCount: 0
    };
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.addMark(marksTree, newMark);
    context.setState(updatedMarkTree);
    return of(VOID);
  }

  @Action(MarksTreeActions.UpdateMark)
  public updateMark(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.UpdateMark
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.updateMark(
      marksTree,
      actionPayload.updatedMark,
      actionPayload.markId
    );
    context.setState(updatedMarkTree);
    return of(VOID);
  }

  @Action(MarksTreeActions.DeleteMark)
  public deleteMark(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.DeleteMark
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.deleteMark(marksTree, actionPayload.markId);
    context.setState(updatedMarkTree);
    if (!actionPayload.withRequest) {
      return of(VOID);
    }
    return this.marksRequestsService.delete(actionPayload.markId).pipe(
      tapError(() => {
        this.alertService.error('Не удалось удалить марку');
        context.setState(marksTree);
      })
    );
  }

  @Action(MarksTreeActions.AddPartMark)
  public addPartMark(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.AddPartMark
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const fakeId: string = createFakeId();
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.addPartMark(marksTree, actionPayload.markId, fakeId);
    context.setState(updatedMarkTree);
    return this.marksRequestsService.addPartMark(actionPayload.markId).pipe(
      tapError(() => {
        this.alertService.error('Не удалось создать часть марки');
        context.setState(marksTree);
      }),
      tap((backendPartMark: PartMarkModel) => {
        const updatedPartMark: Partial<PartMarkNodeModel> = {
          id: backendPartMark.id
        };
        context.setState(MarksTreeState.updatePartMark(updatedMarkTree, updatedPartMark, fakeId));
      }),
      mapToVoid()
    );
  }

  @Action(MarksTreeActions.UpdatePartMark)
  public updatePartMark(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.UpdatePartMark
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.updatePartMark(
      marksTree,
      actionPayload.updatedPartMark,
      actionPayload.partMarkId
    );
    context.setState(updatedMarkTree);
    return of(VOID);
  }

  @Action(MarksTreeActions.DeletePartMark)
  public deletePartMark(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.DeletePartMark
  ): Observable<void> {
    const marksTree: FolderTreeModel[] = context.getState();
    const updatedMarkTree: FolderTreeModel[] = MarksTreeState.deletePartMark(marksTree, actionPayload.partMarkId);
    context.setState(updatedMarkTree);
    return this.marksRequestsService.deleteLastPartMark(actionPayload.markId).pipe(
      tapError(() => {
        this.alertService.error('Не удалось удалить часть марки');
        context.setState(marksTree);
      })
    );
  }

  @Action(MarksTreeActions.UpdateStageMarkCountById)
  public updateStageMarkCountById(
    context: StateContext<FolderTreeModel[]>,
    actionPayload: MarksTreeActions.UpdateStageMarkCountById
  ): Observable<void> {
    const currentMarksTree: FolderTreeModel[] = context.getState();
    const updatedMarksTree: FolderTreeModel[] = MarksTreeState.updateMarksAndPartMarksStageMarksCount(
      currentMarksTree,
      actionPayload.entityId
    );
    context.setState(updatedMarksTree);
    return of(VOID);
  }

  @Action(MarksTreeActions.Clear)
  public clear(context: StateContext<FolderTreeModel[]>): Observable<void> {
    context.setState(null);
    return of(VOID);
  }

  public static getMarks(): (marksTree: FolderTreeModel[]) => MarkModel[] {
    return createSelector([MarksTreeState], (marksTree: FolderTreeModel[]) =>
      MarksTreeState.getMarksFromFolders(marksTree)
    );
  }

  public static getFolderNames(parentFolderId: string = null): (marksTree: FolderTreeModel[]) => string[] {
    return createSelector([MarksTreeState], (marksTree: FolderTreeModel[]) => {
      if (isNullOrUndefined(parentFolderId)) {
        return marksTree.map((folder: FolderTreeModel) => folder.name);
      }
      const folders: FolderTreeModel[] = MarksTreeState.getChildFoldersByFolderId(marksTree, parentFolderId);
      return folders.map((folder: FolderTreeModel) => folder.name);
    });
  }

  public static getPartMarks(parentMarkId: string): (marksTree: FolderTreeModel[]) => PartMarkNodeModel[] {
    return createSelector([MarksTreeState], (marksTree: FolderTreeModel[]) => {
      return MarksTreeState.getPartMarksByMarkId(marksTree, parentMarkId);
    });
  }

  public static getMarkTitleById(markEntityId: string): (marksTree: FolderTreeModel[]) => string {
    return createSelector([MarksTreeState], (marksTree: FolderTreeModel[]) => {
      const targetPartMark: MarkModel = MarksTreeState.getMarksFromFolders(marksTree).find(
        mark => mark.id === markEntityId
      );
      return targetPartMark.title;
    });
  }

  private static getMarksFromFolders(folders: FolderTreeModel[]): MarkModel[] {
    const marks: MarkModel[] = [];
    for (const folder of folders) {
      for (const mark of folder.marks) {
        marks.push(mark);
        marks.push(
          ...mark.parts.map((partMark: PartMarkNodeModel) => ({
            id: partMark.id,
            folderId: mark.folderId,
            title: partMark.name,
            description: partMark.description,
            teamIds: mark.teamIds
          }))
        );
      }
      marks.push(...MarksTreeState.getMarksFromFolders(folder.children));
    }
    return marks;
  }

  private static getChildFoldersByFolderId(folders: FolderTreeModel[], parentFolderId: string): FolderTreeModel[] {
    const childFolders: FolderTreeModel[] = [];
    for (const folder of folders) {
      if (folder.id === parentFolderId) {
        return folder.children;
      }
      childFolders.push(...MarksTreeState.getChildFoldersByFolderId(folder.children, parentFolderId));
    }
    return childFolders;
  }

  private static getPartMarksByMarkId(folders: FolderTreeModel[], markId: string): PartMarkNodeModel[] {
    const partMarks: PartMarkNodeModel[] = [];
    for (const folder of folders) {
      for (const mark of folder.marks) {
        if (mark.id === markId) {
          return mark.parts;
        }
      }
      partMarks.push(...MarksTreeState.getPartMarksByMarkId(folder.children, markId));
    }
    return partMarks;
  }

  private static addFolder(
    folders: FolderTreeModel[],
    newFolder: FolderTreeModel,
    parentId: string
  ): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      if (folder.id === parentId) {
        return {
          ...folder,
          children: [...folder.children, newFolder]
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.addFolder(folder.children, newFolder, parentId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static addMark(folders: FolderTreeModel[], newMark: MarkTreeModel): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      if (folder.id === newMark.folderId) {
        return {
          ...folder,
          marks: [...folder.marks, newMark]
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.addMark(folder.children, newMark);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static addPartMark(folders: FolderTreeModel[], markId: string, fakeId: string): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      let isMarkFound: boolean = false;
      const marks: MarkTreeModel[] = folder.marks.map((mark: MarkTreeModel) => {
        if (mark.id === markId) {
          isMarkFound = true;
          const newPartMark: PartMarkNodeModel = {
            id: fakeId,
            index: mark.parts.length,
            name: `${mark.title} ${mark.parts.length + 1}`,
            description: mark.description,
            stageMarksCount: 0,
            templateTasksCount: mark.templateTasksCount
          };
          const parts: PartMarkNodeModel[] = [...mark.parts, newPartMark];
          return {
            ...mark,
            parts
          };
        }
        return mark;
      });

      if (isMarkFound) {
        return {
          ...folder,
          marks
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.addPartMark(folder.children, markId, fakeId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static updateFolder(
    folders: FolderTreeModel[],
    updatedFolder: Partial<FolderTreeModel>,
    folderId: string
  ): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      if (folder.id === folderId) {
        return {
          ...folder,
          ...updatedFolder
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.updateFolder(folder.children, updatedFolder, folderId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static updateMark(
    folders: FolderTreeModel[],
    updatedMark: Partial<MarkModel>,
    markId: string
  ): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      let isMarkFound: boolean = false;
      const marks: MarkTreeModel[] = folder.marks.map((mark: MarkTreeModel) => {
        if (mark.id !== markId) {
          return mark;
        }
        isMarkFound = true;

        let parts: PartMarkNodeModel[] = mark.parts;
        if (!isNullOrUndefined(updatedMark.title) && mark.title !== updatedMark.title) {
          parts = mark.parts.map((part: PartMarkNodeModel, index: number) => ({
            ...part,
            name: `${updatedMark.title} ${index + 1}`
          }));
        }

        return {
          ...mark,
          ...updatedMark,
          parts
        };
      });

      if (isMarkFound) {
        return {
          ...folder,
          marks
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.updateMark(folder.children, updatedMark, markId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static updatePartMark(
    folders: FolderTreeModel[],
    updatedPartMark: Partial<PartMarkNodeModel>,
    partMarkId: string
  ): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      let isPartMarkFound: boolean = false;
      const marks: MarkTreeModel[] = folder.marks.map((mark: MarkTreeModel) => {
        if (isPartMarkFound) {
          return mark;
        }

        const parts: PartMarkNodeModel[] = mark.parts.map((partMark: PartMarkNodeModel) => {
          if (partMark.id === partMarkId) {
            isPartMarkFound = true;
            return {
              ...partMark,
              ...updatedPartMark
            };
          }
          return partMark;
        });
        return {
          ...mark,
          parts
        };
      });

      if (isPartMarkFound) {
        return {
          ...folder,
          marks
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.updatePartMark(
        folder.children,
        updatedPartMark,
        partMarkId
      );
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static deleteFolder(folders: FolderTreeModel[], folderId: string): FolderTreeModel[] {
    return folders.reduce((filteredFolders: FolderTreeModel[], folder: FolderTreeModel) => {
      if (folder.id === folderId) {
        return filteredFolders;
      }
      const childFolders: FolderTreeModel[] = MarksTreeState.deleteFolder(folder.children, folderId);
      filteredFolders.push({
        ...folder,
        children: childFolders
      });
      return filteredFolders;
    }, []);
  }

  private static deleteMark(folders: FolderTreeModel[], markId: string): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      let isMarkFound: boolean = false;
      const marks: MarkTreeModel[] = folder.marks.filter((mark: MarkTreeModel) => {
        if (mark.id === markId) {
          isMarkFound = true;
          return false;
        }
        return true;
      });

      if (isMarkFound) {
        return {
          ...folder,
          marks
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.deleteMark(folder.children, markId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static deletePartMark(folders: FolderTreeModel[], partMarkId: string): FolderTreeModel[] {
    return folders.map((folder: FolderTreeModel) => {
      let isPartMarkFound: boolean = false;
      const marks: MarkTreeModel[] = folder.marks.map((mark: MarkTreeModel) => {
        if (isPartMarkFound) {
          return mark;
        }

        const parts: PartMarkNodeModel[] = mark.parts.filter((partMark: PartMarkNodeModel) => {
          if (partMark.id === partMarkId) {
            isPartMarkFound = true;
            return false;
          }
          return true;
        });

        return {
          ...mark,
          parts
        };
      });

      if (isPartMarkFound) {
        return {
          ...folder,
          marks
        };
      }

      const childFolders: FolderTreeModel[] = MarksTreeState.deletePartMark(folder.children, partMarkId);
      return {
        ...folder,
        children: childFolders
      };
    });
  }

  private static updateMarksAndPartMarksStageMarksCount(
    marksTree: FolderTreeModel[],
    entityId: string
  ): FolderTreeModel[] {
    return marksTree.map((tree: FolderTreeModel) => {
      const updatedMarks: MarkTreeModel[] = tree.marks.map((mark: MarkTreeModel) => {
        if (mark.id === entityId) {
          return { ...mark, stageMarksCount: mark.stageMarksCount + 1 };
        }
        const updatedPartMarks: PartMarkNodeModel[] = mark.parts.map((part: PartMarkNodeModel) => {
          if (part.id === entityId) {
            return { ...part, stageMarksCount: part.stageMarksCount + 1 };
          }
          return part;
        });
        return { ...mark, parts: updatedPartMarks };
      });
      return {
        ...tree,
        children: MarksTreeState.updateMarksAndPartMarksStageMarksCount(tree.children, entityId),
        marks: updatedMarks
      };
    });
  }
}
