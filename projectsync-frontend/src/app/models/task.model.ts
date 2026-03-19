export type TaskStatus = 'Pending' | 'In Progress' | 'Completed';

export interface ProjectTask {
  taskId: number;
  projectId: number;
  projectName: string;
  title: string;
  description: string;
  assignedTo: number | null;
  assignedMemberName: string;
  status: TaskStatus;
  dueDate: string;
}

export interface CreateTask {
  projectId: number;
  title: string;
  description: string;
  assignedTo: number | null;
  status: TaskStatus;
  dueDate: string;
}
