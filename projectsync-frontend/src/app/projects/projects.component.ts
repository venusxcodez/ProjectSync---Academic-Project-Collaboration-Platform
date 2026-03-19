import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ProjectService } from '../services/project.service';
import { Project, CreateProject } from '../models/project.model';

interface Toast { message: string; type: string; }

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './projects.component.html'
})
export class ProjectsComponent implements OnInit {
  projects: Project[] = [];
  loading = true;
  error = '';
  showForm = false;
  editingId: number | null = null;
  toasts: Toast[] = [];

  showConfirmModal = false;
  confirmMessage = '';
  private pendingDeleteId: number | null = null;

  form: CreateProject = { name: '', description: '', startDate: '', deadline: '' };

  constructor(private svc: ProjectService, private router: Router) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.svc.getAll().subscribe({
      next: data => { this.projects = data; this.loading = false; },
      error: () => { this.error = 'Failed to load projects.'; this.loading = false; }
    });
  }

  openCreate(): void {
    this.editingId = null;
    this.form = { name: '', description: '', startDate: '', deadline: '' };
    this.showForm = true;
  }

  openEdit(p: Project): void {
    this.editingId = p.projectId;
    this.form = {
      name: p.name,
      description: p.description,
      startDate: p.startDate.substring(0, 10),
      deadline: p.deadline.substring(0, 10)
    };
    this.showForm = true;
  }

  save(): void {
    if (!this.form.name.trim()) {
      this.showToast('Project name is required.', 'danger'); return;
    }
    if (this.form.startDate && this.form.deadline) {
      if (new Date(this.form.deadline) <= new Date(this.form.startDate)) {
        this.showToast('Project deadline must be after the start date.', 'danger'); return;
      }
    }
    if (this.editingId) {
      this.svc.update(this.editingId, this.form).subscribe({
        next: () => { this.showForm = false; this.load(); this.showToast('Project updated.', 'success'); },
        error: () => { this.showToast('Failed to save project.', 'danger'); }
      });
    } else {
      this.svc.create(this.form).subscribe({
        next: () => { this.showForm = false; this.load(); this.showToast('Project created.', 'success'); },
        error: () => { this.showToast('Failed to save project.', 'danger'); }
      });
    }
  }

  requestDelete(id: number): void {
    this.pendingDeleteId = id;
    this.confirmMessage = 'Are you sure you want to delete this project? This cannot be undone.';
    this.showConfirmModal = true;
  }

  executeConfirm(): void {
    const deleteId = this.pendingDeleteId;
    this.showConfirmModal = false;
    this.pendingDeleteId = null;

    if (deleteId !== null) {
      this.svc.delete(deleteId).subscribe({
        next: () => { this.load(); this.showToast('Project deleted.', 'success'); },
        error: () => { this.showToast('Failed to delete project.', 'danger'); }
      });
    }
  }

  cancelConfirm(): void {
    this.showConfirmModal = false;
    this.pendingDeleteId = null;
  }

  cancel(): void { this.showForm = false; }

  view(projectId: number): void {
    this.router.navigate(['/projects', projectId]);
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
