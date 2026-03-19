import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskService } from '../services/task.service';
import { ProjectService } from '../services/project.service';
import { MemberService } from '../services/member.service';
import { ProjectTask, CreateTask, TaskStatus } from '../models/task.model';
import { Project } from '../models/project.model';
import { Member } from '../models/member.model';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './tasks.component.html'
})
export class TasksComponent implements OnInit {
  tasks: ProjectTask[] = [];
  projects: Project[] = [];
  members: Member[] = [];
  loading = true;
  error = '';
  showForm = false;
  editingId: number | null = null;
  filterProjectId: number | '' = '';

  statuses: TaskStatus[] = ['Pending', 'In Progress', 'Completed'];

  form: CreateTask = {
    projectId: 0,
    title: '',
    description: '',
    assignedTo: null,
    status: 'Pending',
    dueDate: ''
  };

  constructor(
    private taskSvc: TaskService,
    private projectSvc: ProjectService,
    private memberSvc: MemberService
  ) {}

  ngOnInit(): void {
    this.projectSvc.getAll().subscribe(p => this.projects = p);
    this.memberSvc.getAll().subscribe(m => this.members = m);
    this.loadTasks();
  }

  loadTasks(): void {
    this.loading = true;
    const pid = this.filterProjectId !== '' ? Number(this.filterProjectId) : undefined;
    this.taskSvc.getAll(pid).subscribe({
      next: data => { this.tasks = data; this.loading = false; },
      error: () => { this.error = 'Failed to load tasks.'; this.loading = false; }
    });
  }

  openCreate(): void {
    this.editingId = null;
    this.form = { projectId: 0, title: '', description: '', assignedTo: null, status: 'Pending', dueDate: '' };
    this.showForm = true;
  }

  openEdit(t: ProjectTask): void {
    this.editingId = t.taskId;
    this.form = {
      projectId: t.projectId,
      title: t.title,
      description: t.description,
      assignedTo: t.assignedTo,
      status: t.status,
      dueDate: t.dueDate.substring(0, 10)
    };
    this.showForm = true;
  }

  save(): void {
    if (this.editingId) {
      this.taskSvc.update(this.editingId, this.form).subscribe({ next: () => { this.showForm = false; this.loadTasks(); } });
    } else {
      this.taskSvc.create(this.form).subscribe({ next: () => { this.showForm = false; this.loadTasks(); } });
    }
  }

  delete(id: number): void {
    if (confirm('Delete this task?')) {
      this.taskSvc.delete(id).subscribe({ next: () => this.loadTasks() });
    }
  }

  cancel(): void { this.showForm = false; }

  statusBadge(status: string): string {
    if (status === 'Completed') return 'badge bg-success';
    if (status === 'In Progress') return 'badge bg-warning text-dark';
    return 'badge bg-secondary';
  }
}
