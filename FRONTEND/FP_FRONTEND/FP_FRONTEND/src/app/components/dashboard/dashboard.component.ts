import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { User } from '../../models/auth.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  currentUser: User | null = null;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getCurrentUser();

    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      if (!user) {
        this.router.navigate(['/login']);
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  canAccessManagement(): boolean {
    return this.currentUser?.Role?.toLowerCase() === 'admin' || 
           this.currentUser?.Role?.toLowerCase() === 'staff';
  }

  navigateToAppointmentManagement(): void {
    this.router.navigate(['/appointment-management']);
  }
  
  navigateToPatientManagement(): void {
    this.router.navigate(['/patient-management']);
  }

  navigateToVisitManagement(): void {
    this.router.navigate(['/visits']);
  }

  navigateToProviderManagement(): void {
    this.router.navigate(['/provider-management']);
  }
}
