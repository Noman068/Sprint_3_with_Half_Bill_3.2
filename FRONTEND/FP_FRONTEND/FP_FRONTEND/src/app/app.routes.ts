import { Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';
import { RoleGuard } from './guards/roles.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./components/auth/login/login.component').then(m => m.LoginComponent) },
  { path: 'signup', loadComponent: () => import('./components/auth/signup/signup.component').then(m => m.SignupComponent) },
  { 
    path: 'dashboard', 
    loadComponent: () => import('./components/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [AuthGuard]
  },
  { 
    path: 'patient-management', 
    loadComponent: () => import('./components/patient/patient-management/patient-management.component').then(m => m.PatientManagementComponent),
    canActivate: [AuthGuard,RoleGuard],  data: { roles : ['admin', 'staff']}
  },
  {path: 'provider-management', loadComponent: () => import('./components/provider/provider-management/provider-management.component').then(m => m.ProviderManagementComponent),
   canActivate: [AuthGuard,RoleGuard],data: { roles : ['admin', 'staff']}
  },
  {path: 'appointment-management', loadComponent: () => import('./components/appointment/appointment-management/appointment-management.component').then(m => m.AppointmentManagementComponent),
   canActivate: [AuthGuard,RoleGuard], data: { roles : ['admin', 'staff','clinician']  }
  },

  {path : 'bill-management', loadComponent: () => import('./components/visit/bill/bill.component').then(m => m.BillComponent),
   canActivate: [AuthGuard,RoleGuard] , data: { roles : ['admin', 'staff','billing']  }
  },
  {path : 'bill-line-item-management', loadComponent: () => import('./components/visit/bill/bill-line-item/bill-line-item.component').then(m => m.BillLineItemComponent),
   canActivate: [AuthGuard,RoleGuard],data: { roles : ['admin', 'staff','billing']  }
  },

{ 
    path: 'visits',
    loadComponent: () => import('./components/visit/visit.component').then(m => m.VisitComponent),
    canActivate: [AuthGuard,RoleGuard],data: { roles : ['admin', 'staff','clinician','billing']  }
  }
  ,
  { path: '**', redirectTo: '/login' }
];
