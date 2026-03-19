export interface Project {
  projectId: number;
  name: string;
  description: string;
  startDate: string;
  deadline: string;
  totalTasks: number;
  completedTasks: number;
  completionPercent: number;
}

export interface CreateProject {
  name: string;
  description: string;
  startDate: string;
  deadline: string;
}
