import { FolderTreeModel, MarkTreeModel, ProjectStagesTree, RichMarkModel } from '@app/declarations';
import { isNullOrUndefined } from '@app/functions/is-null-or-undefined.function';

// @todo needs refactoring

export function marksFolderTreeToList(
  tree: FolderTreeModel,
  levelMark: string = '',
  selectedMarks: RichMarkModel[] = []
): FolderTreeModel[] {
  const isNotRoot: boolean = tree.id !== 'root' && tree.name !== 'root';
  let values: FolderTreeModel[] = [];

  const treeMarks: MarkTreeModel[] = tree.marks.filter(mark => {
    let add: boolean = true;
    for (const selectedMark of selectedMarks) {
      if (selectedMark.mark.id === mark.id) {
        add = false;
      }
    }
    return add;
  });

  if (isNotRoot && treeMarks.length !== 0) {
    values.push({ ...tree, name: `(${treeMarks.length}) ${tree.name} ${levelMark}` });
  }
  if (tree.children.length !== 0) {
    for (const element of tree.children) {
      values = [
        ...values,
        ...marksFolderTreeToList(element, isNotRoot ? `< ${tree.name} ${levelMark}` : '', selectedMarks)
      ];
    }
  }
  return values;
}

export function getMarksByFolderId(
  tree: FolderTreeModel,
  folderId: string,
  selectedMarks: RichMarkModel[] = []
): MarkTreeModel[] {
  const foldersList: FolderTreeModel[] = marksFolderTreeToList(tree);
  for (const folder of foldersList) {
    if (folder.id === folderId) {
      return folder.marks.filter(mark => {
        let add: boolean = true;
        for (const selectedMark of selectedMarks) {
          if (selectedMark.mark.id === mark.id) {
            add = false;
          }
        }
        return add;
      });
    }
  }
  return [];
}

export function stagesTreeToList(tree: ProjectStagesTree, levelMark: string = ''): ProjectStagesTree[] {
  let values: ProjectStagesTree[] = [];
  values.push({ ...tree, name: `${tree.name} ${levelMark}` });
  if (!isNullOrUndefined(tree.children)) {
    for (const element of tree.children) {
      values = [...values, ...stagesTreeToList(element, `< ${tree.name} ${levelMark}`)];
    }
  }
  return values;
}
