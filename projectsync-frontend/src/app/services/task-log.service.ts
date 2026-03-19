import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateTaskLog, TaskLog } from '../models/task-log.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class TaskLogService {
  constructor(private http: HttpClient) {}

  getByTask(taskId: number): Observable<TaskLog[]> {
    return this.http.get<TaskLog[]>(`${BASE}/tasklogs/${taskId}`);
  }

  create(dto: CreateTaskLog): Observable<TaskLog> {
    return this.http.post<TaskLog>(`${BASE}/tasklogs`, dto);
  }
}
