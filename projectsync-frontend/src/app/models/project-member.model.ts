export type ProjectMemberRole = 'Lead' | 'Member';

export interface ProjectMember {
  id: number;
  projectId: number;
  memberId: number;
  memberName: string;
  email: string;
  role: ProjectMemberRole;
}

export interface CreateProjectMember {
  projectId: number;
  memberId: number;
  role: ProjectMemberRole;
}
