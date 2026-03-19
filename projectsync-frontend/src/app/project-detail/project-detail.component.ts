import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { ProjectService } from '../services/project.service';
import { MemberService } from '../services/member.service';
import { TaskService } from '../services/task.service';
import { ProjectMemberService } from '../services/project-member.service';
import { TaskLogService } from '../services/task-log.service';
import { Project } from '../models/project.model';
import { Member } from '../models/member.model';
import { CreateProjectMember, ProjectMember } from '../models/project-member.model';
import { CreateTask, ProjectTask, TaskStatus } from '../models/task.model';
import { CreateTaskLog, TaskLog } from '../models/task-log.model';

interface Toast { message: string; type: string; }
interface ActivityLog extends TaskLog { taskTitle: string; }

@Component({
  selector: 'app-project-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './project-detail.component.html'
})
export class ProjectDetailComponent implements OnInit {
  projectId = 0;
  project: Project | null = null;
  allMembers: Member[] = [];
  projectMembers: ProjectMember[] = [];
  tasks: ProjectTask[] = [];
  allLogs: ActivityLog[] = [];
  showActivityLogs = false;
  logsLoading = false;

  loading = true;
  error = '';
  toasts: Toast[] = [];

  showAddMember = false;
  showTaskForm = false;
  showLogForm = false;

  showConfirmModal = false;
  confirmMessage = 'Are you sure you want to delete this item?';
  private pendingAction: (() => void) | null = null;

  memberForm: CreateProjectMember = { projectId: 0, memberId: 0, role: 'Member' };
  taskForm: CreateTask = {
    projectId: 0,
    title: '',
    description: '',
    assignedTo: null,
    status: 'Pending',
    dueDate: ''
  };
  logForm: CreateTaskLog = { taskId: 0, message: '', createdBy: 0 };

  constructor(
    private route: ActivatedRoute,
    private projectService: ProjectService,
    private memberService: MemberService,
    private taskService: TaskService,
    private projectMemberService: ProjectMemberService,
    private taskLogService: TaskLogService
  ) {}

  ngOnInit(): void {
    this.projectId = Number(this.route.snapshot.paramMap.get('id'));
    this.memberForm.projectId = this.projectId;
    this.taskForm.projectId = this.projectId;
    this.loadPage();
  }

  loadPage(): void {
    this.loading = true;
    this.error = '';

    this.projectService.getById(this.projectId).subscribe({
      next: p => {
        this.project = p;
        this.loadMembersAndTasks();
      },
      error: () => {
        this.error = 'Failed to load project details.';
        this.loading = false;
      }
    });

    this.memberService.getAll().subscribe({ next: m => (this.allMembers = m) });
  }

  loadMembersAndTasks(): void {
    this.projectMemberService.getByProject(this.projectId).subscribe({
      next: pm => {
        this.projectMembers = pm;
        this.taskService.getByProject(this.projectId).subscribe({
          next: tasks => {
            this.tasks = tasks;
            this.loading = false;
            if (this.showActivityLogs) {
              this.loadAllLogs();
            }
          },
          error: () => {
            this.error = 'Failed to load tasks.';
            this.loading = false;
          }
        });
      },
      error: () => {
        this.error = 'Failed to load project members.';
        this.loading = false;
      }
    });
  }

  loadAllLogs(): void {
    if (!this.tasks.length) {
      this.allLogs = [];
      return;
    }
    this.logsLoading = true;
    const requests = this.tasks.map(t => this.taskLogService.getByTask(t.taskId));
    forkJoin(requests).subscribe({
      next: results => {
        this.allLogs = results
          .flatMap((logs, i) => logs.map(l => ({ ...l, taskTitle: this.tasks[i].title })))
          .sort((a, b) => new Date(b.createdDate).getTime() - new Date(a.createdDate).getTime());
        this.logsLoading = false;
      },
      error: () => {
        this.showToast('Failed to load activity logs.', 'danger');
        this.logsLoading = false;
      }
    });
  }

  toggleActivityLogs(): void {
    this.showActivityLogs = !this.showActivityLogs;
    if (this.showActivityLogs) {
      this.loadAllLogs();
    }
  }

  get completionPercent(): number {
    if (!this.tasks.length) return 0;
    const completed = this.tasks.filter(t => t.status === 'Completed').length;
    return Math.round((completed / this.tasks.length) * 100);
  }

  get availableMembers(): Member[] {
    const assignedIds = new Set(this.projectMembers.map(pm => pm.memberId));
    return this.allMembers.filter(m => !assignedIds.has(m.memberId));
  }

  openAddMember(): void {
    if (this.availableMembers.length === 0) {
      this.showToast('All members are already assigned to this project.', 'warning');
      return;
    }
    this.memberForm = { projectId: this.projectId, memberId: 0, role: 'Member' };
    this.showAddMember = true;
  }

  saveMember(): void {
    if (!this.memberForm.memberId) {
      this.showToast('Please select a member.', 'danger');
      return;
    }
    this.projectMemberService.create(this.memberForm).subscribe({
      next: () => {
        this.showAddMember = false;
        this.loadMembersAndTasks();
        this.showToast('Member assigned to project.', 'success');
      },
      error: () => this.showToast('Failed to assign member.', 'danger')
    });
  }

  openTaskForm(): void {
    this.taskForm = {
      projectId: this.projectId,
      title: '',
      description: '',
      assignedTo: null,
      status: 'Pending',
      dueDate: ''
    };
    this.showTaskForm = true;
  }

  saveTask(): void {
    if (!this.taskForm.title.trim()) {
      this.showToast('Task title is required.', 'danger');
      return;
    }
    if (this.taskForm.dueDate) {
      const today = new Date();
      today.setHours(0, 0, 0, 0);
      const due = new Date(this.taskForm.dueDate);
      if (due < today) {
        this.showToast('Task due date cannot be in the past.', 'danger');
        return;
      }
      if (this.project?.deadline) {
        const deadline = new Date(this.project.deadline);
        deadline.setHours(23, 59, 59, 999);
        if (due > deadline) {
          this.showToast('Task due date cannot exceed the project deadline.', 'danger');
          return;
        }
      }
    }
    this.taskService.create(this.taskForm).subscribe({
      next: () => {
        this.showTaskForm = false;
        this.loadMembersAndTasks();
        this.showToast('Task created successfully.', 'success');
      },
      error: () => this.showToast('Failed to create task.', 'danger')
    });
  }

  canAdvance(task: ProjectTask): boolean {
    return task.status !== 'Completed';
  }

  advanceStatus(task: ProjectTask): void {
    const nextStatus: TaskStatus =
      task.status === 'Pending' ? 'In Progress' : 'Completed';

    const updated: CreateTask = {
      projectId: task.projectId,
      title: task.title,
      description: task.description,
      assignedTo: task.assignedTo,
      status: nextStatus,
      dueDate: task.dueDate.substring(0, 10)
    };

    this.taskService.update(task.taskId, updated).subscribe({
      next: () => { this.loadMembersAndTasks(); this.showToast('Task status updated.', 'success'); },
      error: () => this.showToast('Failed to update task status.', 'danger')
    });
  }

  deleteTask(taskId: number): void {
    this.requestConfirm('Are you sure you want to delete this task?', () => {
      this.taskService.delete(taskId).subscribe({
        next: () => {
          this.loadMembersAndTasks();
          if (this.showActivityLogs) this.loadAllLogs();
          this.showToast('Task deleted.', 'success');
        },
        error: () => this.showToast('Failed to delete task.', 'danger')
      });
    });
  }

  openLogForm(taskId: number): void {
    const task = this.tasks.find(t => t.taskId === taskId);
    const createdBy = task?.assignedTo ?? (this.projectMembers[0]?.memberId ?? 0);
    if (!createdBy) {
      this.showToast('Please assign a member to this task before adding a log.', 'warning');
      return;
    }
    this.logForm = { taskId, message: '', createdBy };
    this.showLogForm = true;
  }

  saveLog(): void {
    if (!this.logForm.message.trim()) {
      this.showToast('Log message is required.', 'danger');
      return;
    }
    this.taskLogService.create(this.logForm).subscribe({
      next: () => {
        this.showLogForm = false;
        if (this.showActivityLogs) this.loadAllLogs();
        this.showToast('Log added successfully.', 'success');
      },
      error: () => this.showToast('Failed to add log.', 'danger')
    });
  }

  requestConfirm(message: string, action: () => void): void {
    this.confirmMessage = message;
    this.pendingAction = action;
    this.showConfirmModal = true;
  }

  executeConfirm(): void {
    const action = this.pendingAction;
    this.showConfirmModal = false;
    this.pendingAction = null;
    if (action) action();
  }

  cancelConfirm(): void {
    this.showConfirmModal = false;
    this.pendingAction = null;
  }

  cancelAllModals(): void {
    this.showAddMember = false;
    this.showTaskForm = false;
    this.showLogForm = false;
  }

  showToast(message: string, type: string): void {
    const t: Toast = { message, type };
    this.toasts.push(t);
    setTimeout(() => this.dismissToast(t), 4000);
  }

  dismissToast(t: Toast): void {
    this.toasts = this.toasts.filter(x => x !== t);
  }

  onConfirmEnter(event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    if (this.showConfirmModal) {
      this.executeConfirm();
    }
  }
}

