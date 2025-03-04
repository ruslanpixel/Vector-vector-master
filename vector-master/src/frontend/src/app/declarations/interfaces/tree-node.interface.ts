export interface TreeNode<DataT> {
  id: string;
  parentId: string;
  name: string;
  data: DataT;
  children: TreeNode<DataT>[];
}
