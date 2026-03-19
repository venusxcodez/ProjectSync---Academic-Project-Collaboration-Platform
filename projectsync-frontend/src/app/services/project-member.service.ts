import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateProjectMember, ProjectMember } from '../models/project-member.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class ProjectMemberService {
  constructor(private http: HttpClient) {}

  getByProject(projectId: number): Observable<ProjectMember[]> {
    return this.http.get<ProjectMember[]>(`${BASE}/projectmembers/${projectId}`);
  }

  create(dto: CreateProjectMember): Observable<ProjectMember> {
    return this.http.post<ProjectMember>(`${BASE}/projectmembers`, dto);
  }
}
