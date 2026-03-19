import { Component, OnDestroy, OnInit, ChangeDetectorRef, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../services/dashboard.service';
import { Dashboard } from '../models/dashboard.model';
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit, OnDestroy {
  @ViewChild('statusBarChart') statusBarChartRef!: ElementRef<HTMLCanvasElement>;

  stats: Dashboard = {
    totalProjects: 0,
    totalTasks: 0,
    completedTasks: 0,
    pendingTasks: 0,
    inProgressTasks: 0,
    overallCompletion: 0
  };
  loading = true;
  error = '';
  private chart: Chart | null = null;

  constructor(private svc: DashboardService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.svc.getDashboard().subscribe({
      next: data => {
        this.stats = data;
        this.loading = false;
        this.cdr.detectChanges();
        this.renderChart();
      },
      error: () => { this.error = 'Failed to load dashboard data.'; this.loading = false; }
    });
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  private renderChart(): void {
    this.chart?.destroy();
    this.chart = new Chart(this.statusBarChartRef.nativeElement, {
      type: 'bar',
      data: {
        labels: ['Pending', 'In Progress', 'Completed'],
        datasets: [{
          label: 'Tasks',
          data: [this.stats.pendingTasks, this.stats.inProgressTasks, this.stats.completedTasks],
          backgroundColor: ['#dc3545', '#ffc107', '#198754']
        }]
      },
      options: {
        responsive: true,
        scales: {
          x: {
            ticks: { color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.16)' }
          },
          y: {
            beginAtZero: true,
            ticks: { stepSize: 1, color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.16)' }
          }
        },
        plugins: { legend: { display: false } }
      }
    });
  }
}
