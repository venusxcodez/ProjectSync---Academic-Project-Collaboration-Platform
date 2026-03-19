export interface TaskLog {
  logId: number;
  taskId: number;
  message: string;
  createdBy: number;
  createdByName: string;
  createdDate: string;
}

export interface CreateTaskLog {
  taskId: number;
  message: string;
  createdBy: number;
}
