import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PackageIssueService } from '../../services/package-issue.service';

interface IssueStatistics {
  totalIssues: number;
  openIssues: number;
  inProgressIssues: number;
  resolvedIssues: number;
  resolutionRate: number;
  issuesThisWeek: number;
  issuesThisMonth: number;
}

@Component({
  selector: 'app-statistics-sidebar',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './statistics-sidebar.component.html',
  styleUrls: ['./statistics-sidebar.component.scss']
})
export class StatisticsSidebarComponent implements OnInit {
  statistics: IssueStatistics | null = null;
  loading = true;
  error = false;

  constructor(private issueService: PackageIssueService) {}

  ngOnInit(): void {
    this.loadStatistics();
  }

  loadStatistics(): void {
    this.loading = true;
    this.error = false;

    this.issueService.getStatistics().subscribe({
      next: (data: IssueStatistics) => {
        this.statistics = data;
        this.loading = false;
      },
      error: (error: any) => {
        this.error = true;
        this.loading = false;
        console.error('Error loading statistics:', error);
      }
    });
  }

  getStatusColor(status: string): string {
    switch (status.toLowerCase()) {
      case 'open': return '#f44336';
      case 'in progress': return '#ff9800';
      case 'resolved': return '#4caf50';
      default: return '#757575';
    }
  }
}
