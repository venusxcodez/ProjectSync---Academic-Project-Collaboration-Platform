import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Member, CreateMember } from '../models/member.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class MemberService {
  constructor(private http: HttpClient) {}

  getAll(): Observable<Member[]> {
    return this.http.get<Member[]>(`${BASE}/members`);
  }

  create(dto: CreateMember): Observable<Member> {
    return this.http.post<Member>(`${BASE}/members`, dto);
  }
}
