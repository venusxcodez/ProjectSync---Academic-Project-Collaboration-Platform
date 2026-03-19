export interface Dashboard {
  totalProjects: number;
  totalTasks: number;
  completedTasks: number;
  pendingTasks: number;
  inProgressTasks: number;
  overallCompletion: number;
}

export interface ProjectProgress {
  projectName: string;
  totalTasks: number;
  completedTasks: number;
  completionPercent: number;
}

export interface MemberTaskStats {
  memberName: string;
  tasksAssigned: number;
  tasksCompleted: number;
}

export interface Analytics {
  projectProgress: ProjectProgress[];
  memberStats: MemberTaskStats[];
  totalCompleted: number;
  totalPending: number;
  totalInProgress: number;
}
