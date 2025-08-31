import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { IssueListComponent } from './components/issue-list/issue-list.component';
import { StatisticsSidebarComponent } from './components/statistics-sidebar/statistics-sidebar.component';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, IssueListComponent, StatisticsSidebarComponent, HttpClientModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  title = 'UPS Package Issue Tracker';
}
