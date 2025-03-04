import { sortByProperty } from '@app/functions';

import { FolderTreeModel, MarkTreeModel, PartMarkNodeModel } from '../../models';

export class MarksTreeSorter {
  public sortFolders(folders: FolderTreeModel[]): FolderTreeModel[] {
    const foldersWithSortedChildren: FolderTreeModel[] = folders.map((folder: FolderTreeModel) => {
      const childFolders: FolderTreeModel[] = this.sortFolders(folder.children);
      const childMarks: MarkTreeModel[] = this.sortMarks(folder.marks);

      return {
        ...folder,
        children: childFolders,
        marks: childMarks
      };
    });

    return sortByProperty(foldersWithSortedChildren, ['name']);
  }

  private sortMarks(marks: MarkTreeModel[]): MarkTreeModel[] {
    const marksWithSortedChildren: MarkTreeModel[] = marks.map((mark: MarkTreeModel) => {
      const childPartMarks: PartMarkNodeModel[] = this.sortPartMarks(mark.parts);

      return {
        ...mark,
        parts: childPartMarks
      };
    });

    return sortByProperty(marksWithSortedChildren, ['title']);
  }

  private sortPartMarks(partMarks: PartMarkNodeModel[]): PartMarkNodeModel[] {
    return sortByProperty(partMarks, ['index']);
  }
}
