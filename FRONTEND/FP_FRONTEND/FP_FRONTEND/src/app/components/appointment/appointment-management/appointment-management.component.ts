import { Component, OnInit, AfterViewInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AppointmentService } from '../../../services/appointment.service';
import { ProviderService } from '../../../services/provider.service';
import { PatientService } from '../../../services/patient.service';
import { VisitService } from '../../../services/visit.service';
import { AppointmentDto, CreateAppointmentDto } from '../../../models/appointment.models';
import { ProviderDto } from '../../../models/provider.models';
import { PatientDto } from '../../../models/patient.models';
import { VisitDto } from '../../../models/visit.models';
import { Router } from '@angular/router';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';  
import { MatButtonModule } from '@angular/material/button';
import { NavbarComponent } from '../../navbar/navbar.component';

@Component({
  selector: 'app-appointment-management',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
    MatOptionModule,
    NavbarComponent
  ],
  templateUrl: './appointment-management.component.html',
  styleUrls: ['./appointment-management.component.scss']
})
export class AppointmentManagementComponent implements OnInit, AfterViewInit {
  appointments: AppointmentDto[] = [];
  providers: ProviderDto[] = [];
  patients: PatientDto[] = [];
   visitMap: { [appointmentId: number]: VisitDto } = {};
  createForm: FormGroup;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  dataSource = new MatTableDataSource<AppointmentDto>([]);
  displayedColumns: string[] = [
    'PatientName',
    'ProviderName',
    'AppointmentDate',
    'StartTime',
    'EndTime',
    'Status',
    'Actions'
  ];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private fb: FormBuilder,
    private appointmentService: AppointmentService,
    private providerService: ProviderService,
    private patientService: PatientService,
    private visitService: VisitService,
    private router: Router
  ) {
    this.createForm = this.fb.group({
      PatientId: [null, Validators.required],
      ProviderId: [null, Validators.required],
      AppointmentDate: ['', Validators.required],
      StartTime: ['', Validators.required],
      EndTime: ['', Validators.required],
      status: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadAppointments();
    this.loadProviders();
    this.loadPatients();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  loadAppointments(): void {
    this.isLoading = true;
    this.appointmentService.getAllAppointments().subscribe({
      next: (appointments) => {
        this.isLoading = false;
        this.appointments = appointments;
        this.dataSource.data = appointments;

        
        appointments.forEach((appt) => {
          this.visitService.getVisitByAppointmentId(appt.AppointmentId).subscribe({
            next: (visit) => {
              if (visit) {
                this.visitMap[appt.AppointmentId] = visit;
              }
            },
            error: () => {
              
            }
          });
        });
      },
      error: () => {
        this.isLoading = false;
        this.errorMessage = 'Failed to load appointments';
      }
    });
  }

  loadProviders(): void {
    this.providerService.getAllProviders().subscribe({
      next: (providers) => this.providers = providers,
      error: () => this.errorMessage = 'Failed to load providers'
    });
  }

  loadPatients(): void {
    this.patientService.getAllPatients().subscribe({
      next: (patients) => this.patients = patients,
      error: () => this.errorMessage = 'Failed to load patients'
    });
  }

  onCreateSubmit(): void {
    if (!this.createForm.valid) {
      this.errorMessage = 'Please fill in all fields correctly';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const formValue = this.createForm.value;
    const appointmentDate = new Date(`${formValue.AppointmentDate}T${formValue.StartTime}:00`);

    const createRequest: CreateAppointmentDto = {
      PatientId: formValue.PatientId,
      ProviderId: formValue.ProviderId,
      AppointmentDate: appointmentDate.toISOString(),
      StartTime: formValue.StartTime + ':00',
      EndTime: formValue.EndTime + ':00',
      Status: formValue.status
    };

    this.appointmentService.createAppointment(createRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.Success) {
          this.successMessage = response.Message;
          this.createForm.reset();
          this.loadAppointments();
        } else {
          this.errorMessage = response.Message;
        }
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = err.error?.Message || 'Failed to create appointment';
      }
    });
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  gotoDashBoard(): void {
    this.router.navigate(['/dashboard']);
  }


 

 changeStatus(appointment: AppointmentDto, newStatus: string): void {
  this.errorMessage = '';
  this.successMessage = '';

  this.appointmentService.updateAppointmentStatus({
    AppointmentId: appointment.AppointmentId,
    Status: newStatus
  }).subscribe({
    next: (res) => {
      if (res.Success) {
        this.successMessage = res.Message;
        
        appointment.Status = newStatus;
      } else {
        this.errorMessage = res.Message;
      }
    },
    error: (err) => {
      this.errorMessage = err.error?.Message || 'Failed to update status';
    }
  });
}



  openVisitForm(appointment: AppointmentDto): void {
    const visit = this.visitMap[appointment.AppointmentId];

    if (visit) {
      
      this.router.navigate(['/visits'], {
        queryParams: { appointmentId: appointment.AppointmentId, visitId: visit.VisitId }
      });
    } else {
      
      this.router.navigate(['/visits'], {
        queryParams: { appointmentId: appointment.AppointmentId }
      });
    }
  }

}
