import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Dashboard, Analytics } from '../models/dashboard.model';

const BASE = 'http://localhost:5174/api';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  constructor(private http: HttpClient) {}

  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${BASE}/dashboard`);
  }

  getAnalytics(): Observable<Analytics> {
    return this.http.get<Analytics>(`${BASE}/analytics`);
  }
}
