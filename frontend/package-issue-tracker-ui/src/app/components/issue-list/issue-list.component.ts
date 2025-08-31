import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSnackBarModule, MatSnackBar } from '@angular/material/snack-bar';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { PackageIssue } from '../../models/package-issue';
import { PackageIssueService } from '../../services/package-issue.service';

@Component({
  selector: 'app-issue-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSnackBarModule,
    MatCardModule,
    MatChipsModule
  ],
  templateUrl: './issue-list.component.html',
  styleUrls: ['./issue-list.component.scss']
})
export class IssueListComponent implements OnInit {
  issues: PackageIssue[] = [];
  displayedColumns: string[] = ['trackingId', 'description', 'status', 'createdAt', 'actions'];
  issueForm: FormGroup;
  isEditing = false;
  selectedIssue: PackageIssue | null = null;
  showForm = false;

  constructor(
    private issueService: PackageIssueService,
    private fb: FormBuilder,
    private snackBar: MatSnackBar
  ) {
    this.issueForm = this.fb.group({
      trackingId: ['', Validators.required],
      description: ['', Validators.required],
      status: ['Open', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadIssues();
  }

  loadIssues(): void {
    this.issueService.getIssues().subscribe({
      next: (issues) => {
        this.issues = issues;
      },
      error: (error) => {
        this.showMessage('Error loading issues', 'error');
      }
    });
  }

  showCreateForm(): void {
    this.isEditing = false;
    this.selectedIssue = null;
    this.issueForm.reset({ status: 'Open' });
    this.showForm = true;
  }

  showEditForm(issue: PackageIssue): void {
    this.isEditing = true;
    this.selectedIssue = issue;
    this.issueForm.patchValue({
      trackingId: issue.trackingId,
      description: issue.description,
      status: issue.status
    });
    this.showForm = true;
  }

  cancelForm(): void {
    this.showForm = false;
    this.issueForm.reset();
    this.selectedIssue = null;
  }

  onSubmit(): void {
    if (this.issueForm.valid) {
      const issueData = this.issueForm.value;
      
      if (this.isEditing && this.selectedIssue) {
        const updatedIssue: PackageIssue = {
          ...this.selectedIssue,
          ...issueData
        };
        
        this.issueService.updateIssue(updatedIssue).subscribe({
          next: () => {
            this.showMessage('Issue updated successfully', 'success');
            this.loadIssues();
            this.cancelForm();
          },
          error: (error) => {
            this.showMessage('Error updating issue', 'error');
          }
        });
      } else {
        this.issueService.createIssue(issueData).subscribe({
          next: () => {
            this.showMessage('Issue created successfully', 'success');
            this.loadIssues();
            this.cancelForm();
          },
          error: (error) => {
            this.showMessage('Error creating issue', 'error');
          }
        });
      }
    }
  }

  deleteIssue(id: number): void {
    if (confirm('Are you sure you want to delete this issue?')) {
      this.issueService.deleteIssue(id).subscribe({
        next: () => {
          this.showMessage('Issue deleted successfully', 'success');
          this.loadIssues();
        },
        error: (error) => {
          this.showMessage('Error deleting issue', 'error');
        }
      });
    }
  }

  getAiSuggestion(issue: PackageIssue): void {
    if (issue.id) {
      this.issueService.getAiSuggestion(issue.id).subscribe({
        next: (response) => {
          issue.aiSuggestion = response.suggestion;
          this.showMessage('AI suggestion generated', 'success');
        },
        error: (error) => {
          this.showMessage('Error getting AI suggestion', 'error');
        }
      });
    }
  }

  private showMessage(message: string, type: 'success' | 'error'): void {
    this.snackBar.open(message, 'Close', {
      duration: 3000,
      horizontalPosition: 'center',
      verticalPosition: 'bottom'
    });
  }

  getStatusColor(status: string): string {
    switch (status.toLowerCase()) {
      case 'open': return 'primary';
      case 'in progress': return 'accent';
      case 'resolved': return 'warn';
      default: return 'primary';
    }
  }
}
