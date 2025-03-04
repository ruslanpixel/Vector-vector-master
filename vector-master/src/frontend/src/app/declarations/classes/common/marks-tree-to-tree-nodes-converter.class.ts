import { isNonEmptyArray, stringFilterPredicate } from '@app/functions';

import { MarksTreeNodeData, TreeNode } from '../../interfaces';
import { FolderTreeModel, MarkTreeModel, PartMarkNodeModel } from '../../models';

export class MarksTreeToTreeNodesConverter {
  public foldersToTreeNodes(
    folders: FolderTreeModel[],
    parentId: string = null,
    filterValue: string,
    filterOnlyMarkNames: boolean
  ): TreeNode<MarksTreeNodeData>[] {
    return folders.reduce((nodes: TreeNode<MarksTreeNodeData>[], folder: FolderTreeModel) => {
      const satisfiesTheFilter: boolean = !filterOnlyMarkNames && stringFilterPredicate(filterValue, folder.name);

      const childFolders: TreeNode<MarksTreeNodeData>[] = this.foldersToTreeNodes(
        folder.children,
        folder.id,
        filterValue,
        filterOnlyMarkNames
      );
      const childMarks: TreeNode<MarksTreeNodeData>[] = this.marksToTreeNodes(
        folder.marks,
        folder.id,
        filterValue,
        filterOnlyMarkNames
      );

      if (filterValue !== '' && !isNonEmptyArray(childFolders) && !isNonEmptyArray(childMarks) && !satisfiesTheFilter) {
        return nodes;
      }

      const data: MarksTreeNodeData = {
        type: 'folder',
        data: folder
      };

      nodes.push({
        id: folder.id,
        parentId,
        name: folder.name,
        data,
        children: [...childFolders, ...childMarks]
      });
      return nodes;
    }, []);
  }

  private marksToTreeNodes(
    marks: MarkTreeModel[],
    parentId: string,
    filterValue: string,
    filterOnlyMarkNames: boolean
  ): TreeNode<MarksTreeNodeData>[] {
    return marks.reduce((nodes: TreeNode<MarksTreeNodeData>[], mark: MarkTreeModel) => {
      const satisfiesTheFilter: boolean =
        stringFilterPredicate(filterValue, mark.title) ||
        (!filterOnlyMarkNames && stringFilterPredicate(filterValue, mark.description));

      const childPartMarks: TreeNode<MarksTreeNodeData>[] = this.partMarksToTreeNodes(
        mark.parts,
        mark.id,
        filterValue,
        filterOnlyMarkNames
      );

      if (filterValue !== '' && !isNonEmptyArray(childPartMarks) && !satisfiesTheFilter) {
        return nodes;
      }

      const data: MarksTreeNodeData = {
        type: 'mark',
        data: mark
      };

      nodes.push({
        id: mark.id,
        parentId,
        name: mark.title,
        data,
        children: childPartMarks
      });
      return nodes;
    }, []);
  }

  private partMarksToTreeNodes(
    partMarks: PartMarkNodeModel[],
    parentId: string,
    filterValue: string,
    filterOnlyMarkNames: boolean
  ): TreeNode<MarksTreeNodeData>[] {
    return partMarks.reduce((nodes: TreeNode<MarksTreeNodeData>[], partMark: PartMarkNodeModel) => {
      const satisfiesTheFilter: boolean =
        stringFilterPredicate(filterValue, partMark.name) ||
        (!filterOnlyMarkNames && stringFilterPredicate(filterValue, partMark.description));

      if (filterValue !== '' && !satisfiesTheFilter) {
        return nodes;
      }

      const data: MarksTreeNodeData = {
        type: 'part-mark',
        data: partMark
      };

      nodes.push({
        id: partMark.id,
        parentId,
        name: partMark.name,
        data,
        children: []
      });
      return nodes;
    }, []);
  }
}
