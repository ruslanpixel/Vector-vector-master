import { ProjectStagesTree, StageIndexElementModel } from '@app/declarations';

export function sortTreeByStagesIndexes(
  tree: ProjectStagesTree[],
  indexesModel: StageIndexElementModel[]
): ProjectStagesTree[] {
  const error: () => Error = (): Error => new Error('Invalid tree');

  const recursiveTreeSort: (
    treeNodes: ProjectStagesTree[],
    indexesNodes: StageIndexElementModel[]
  ) => ProjectStagesTree[] = (
    treeNodes: ProjectStagesTree[],
    indexesNodes: StageIndexElementModel[]
  ): ProjectStagesTree[] => {
    if (treeNodes.length !== indexesNodes.length) {
      throw error();
    }

    const result: ProjectStagesTree[] = new Array<ProjectStagesTree>(treeNodes.length);
    for (let i: number = 0; i < treeNodes.length; i++) {
      const index: number = indexesNodes.findIndex(indexNode => indexNode.id === treeNodes[i].id);
      if (index === -1) {
        throw error();
      }

      result[index] = {
        ...treeNodes[i],
        children: recursiveTreeSort(treeNodes[i].children, indexesNodes[index].children)
      };
    }

    return result;
  };

  try {
    return recursiveTreeSort(tree, indexesModel);
  } catch (error) {
    return tree;
  }
}
