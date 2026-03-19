import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Project, CreateProject } from '../models/project.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<Project[]> {
    return this.http.get<Project[]>(`${BASE}/projects`);
  }

  getById(id: number): Observable<Project> {
    return this.http.get<Project>(`${BASE}/projects/${id}`);
  }

  create(dto: CreateProject): Observable<Project> {
    return this.http.post<Project>(`${BASE}/projects`, dto);
  }

  update(id: number, dto: CreateProject): Observable<Project> {
    return this.http.put<Project>(`${BASE}/projects/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE}/projects/${id}`);
  }
}
