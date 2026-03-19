import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { ProjectTask, CreateTask } from '../models/task.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class TaskService {
  constructor(private http: HttpClient) {}

  getAll(projectId?: number): Observable<ProjectTask[]> {
    if (!projectId) {
      return of([]);
    }
    return this.getByProject(projectId);
  }

  getByProject(projectId: number): Observable<ProjectTask[]> {
    return this.http.get<ProjectTask[]>(`${BASE}/tasks/${projectId}`);
  }

  create(dto: CreateTask): Observable<ProjectTask> {
    return this.http.post<ProjectTask>(`${BASE}/tasks`, dto);
  }

  update(id: number, dto: CreateTask): Observable<ProjectTask> {
    return this.http.put<ProjectTask>(`${BASE}/tasks/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE}/tasks/${id}`);
  }
}
