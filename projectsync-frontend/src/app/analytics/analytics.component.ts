import { Component, OnInit, ChangeDetectorRef, ElementRef, ViewChild, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DashboardService } from '../services/dashboard.service';
import { Analytics } from '../models/dashboard.model';
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);

@Component({
  selector: 'app-analytics',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './analytics.component.html'
})
export class AnalyticsComponent implements OnInit, OnDestroy {
  @ViewChild('donutChart') donutRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('barChart') barRef!: ElementRef<HTMLCanvasElement>;
  @ViewChild('projectChart') projectRef!: ElementRef<HTMLCanvasElement>;

  analytics: Analytics | null = null;
  loading = true;
  error = '';
  hasTaskData = false;

  private chartInstances: Chart[] = [];

  constructor(private svc: DashboardService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.svc.getAnalytics().subscribe({
      next: data => {
        this.analytics = data;
        this.hasTaskData = (data.totalCompleted + data.totalPending + data.totalInProgress) > 0;
        this.loading = false;
        // Let Angular render the *ngIf canvases first, then draw charts
        this.cdr.detectChanges();
        this.renderCharts();
      },
      error: () => { this.error = 'Failed to load analytics.'; this.loading = false; }
    });
  }

  ngOnDestroy(): void {
    this.destroyCharts();
  }

  private destroyCharts(): void {
    this.chartInstances.forEach(c => c.destroy());
    this.chartInstances = [];
  }

  renderCharts(): void {
    if (!this.analytics) return;
    // Destroy any previous instances to avoid "canvas already in use"
    this.destroyCharts();
    const a = this.analytics;

    // Task status donut
    const donutChart = new Chart(this.donutRef.nativeElement, {
      type: 'doughnut',
      data: {
        labels: ['Completed', 'In Progress', 'Pending'],
        datasets: [{
          data: [a.totalCompleted, a.totalInProgress, a.totalPending],
          backgroundColor: ['#198754', '#ffc107', '#dc3545'],
          borderWidth: 2
        }]
      },
      options: {
        responsive: true,
        plugins: { legend: { position: 'bottom' } }
      }
    });
    this.chartInstances.push(donutChart);

    // Member bar chart
    const barChart = new Chart(this.barRef.nativeElement, {
      type: 'bar',
      data: {
        labels: a.memberStats.length ? a.memberStats.map(m => m.memberName) : ['No members yet'],
        datasets: [
          { label: 'Assigned', data: a.memberStats.map(m => m.tasksAssigned), backgroundColor: '#0d6efd' },
          { label: 'Completed', data: a.memberStats.map(m => m.tasksCompleted), backgroundColor: '#198754' }
        ]
      },
      options: {
        responsive: true,
        scales: {
          x: {
            ticks: { color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.12)' }
          },
          y: {
            beginAtZero: true,
            ticks: { stepSize: 1, color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.12)' }
          }
        },
        plugins: { legend: { position: 'bottom' } }
      }
    });
    this.chartInstances.push(barChart);

    // Project progress horizontal bar
    const projectChart = new Chart(this.projectRef.nativeElement, {
      type: 'bar',
      data: {
        labels: a.projectProgress.length ? a.projectProgress.map(p => p.projectName) : ['No projects yet'],
        datasets: [{
          label: 'Completion %',
          data: a.projectProgress.length ? a.projectProgress.map(p => p.completionPercent) : [0],
          backgroundColor: '#0dcaf0'
        }]
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        scales: {
          x: {
            beginAtZero: true,
            max: 100,
            ticks: { color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.12)' }
          },
          y: {
            ticks: { color: '#e8f6ff' },
            grid: { color: 'rgba(145, 196, 220, 0.12)' }
          }
        },
        plugins: { legend: { display: false } }
      }
    });
    this.chartInstances.push(projectChart);
  }
}
