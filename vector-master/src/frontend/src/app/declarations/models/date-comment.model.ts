export interface DateCommentModel {
  id: string;
  taskId: string;
  userTaskId: string;
  userId: string;
  date: Date;
  text: string;
  createdDate: Date;
  createdById: string;
}
