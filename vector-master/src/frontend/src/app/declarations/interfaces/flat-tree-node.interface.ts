export interface FlatTreeNode<DataT> {
  id: string;
  parentId: string;
  level: number;
  name: string;
  hasChildren: boolean;
  data: DataT;
}
