import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MemberService } from '../services/member.service';
import { Member, CreateMember } from '../models/member.model';

interface Toast { message: string; type: string; }

@Component({
  selector: 'app-members',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './members.component.html'
})
export class MembersComponent implements OnInit {
  members: Member[] = [];
  loading = true;
  error = '';
  showForm = false;
  toasts: Toast[] = [];

  form: CreateMember = { name: '', email: '' };

  constructor(private svc: MemberService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.svc.getAll().subscribe({
      next: data => { this.members = data; this.loading = false; },
      error: () => { this.error = 'Failed to load members.'; this.loading = false; }
    });
  }

  openCreate(): void {
    this.form = { name: '', email: '' };
    this.showForm = true;
  }

  save(): void {
    if (!this.form.name.trim()) {
      this.showToast('Name is required.', 'danger'); return;
    }
    if (!this.form.email.trim() || !this.form.email.includes('@')) {
      this.showToast('A valid email address is required.', 'danger'); return;
    }
    this.svc.create(this.form).subscribe({
      next: () => { this.showForm = false; this.load(); this.showToast('Member added successfully.', 'success'); },
      error: () => { this.showToast('Failed to save member.', 'danger'); }
    });
  }

  cancel(): void { this.showForm = false; }

  showToast(message: string, type: string): void {
    const t: Toast = { message, type };
    this.toasts.push(t);
    setTimeout(() => this.dismissToast(t), 4000);
  }

  dismissToast(t: Toast): void {
    this.toasts = this.toasts.filter(x => x !== t);
  }
}
