import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { Router , RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PatientService } from '../../../services/patient.service';
import { NavbarComponent } from '../../navbar/navbar.component';  
import {
  PatientDto,
  CreatePatientRequest,
  UpdatePatientRequest
} from '../../../models/patient.models';
import { AlphabetsOnlyDirective } from '../../../directives/alphabets-only.directive';

@Component({
  selector: 'app-patient-management',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    AlphabetsOnlyDirective,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    NavbarComponent
  ],
  templateUrl: './patient-management.component.html',
  styleUrl: './patient-management.component.scss'
})
export class PatientManagementComponent implements OnInit, AfterViewInit {
  patients: PatientDto[] = [];
  dataSource = new MatTableDataSource<PatientDto>([]);
  displayedColumns: string[] = [
    'Firstname',
    'Lastname',
    'Gender',
    'Email',
    'PhoneNo',
    'EmergencyPhone',
    'UserAddress',
    'actions'
  ];

  isLoading = false;
  errorMessage = '';
  successMessage = '';

  showCreateForm = false;
  showEditForm = false;
  editingPatient: PatientDto | null = null;

  createForm: FormGroup;
  editForm: FormGroup;

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private patientService: PatientService,
    private fb: FormBuilder,
    private router: Router
  ) {
    this.createForm = this.fb.group({
      Firstname: ['', [Validators.required]],
      Lastname: ['', [Validators.required]],
      Gender: ['', [Validators.required]],
      Email: ['', [Validators.required, Validators.email]],
      PhoneNo: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]],
      EmergencyPhone: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]],
      UserAddress: ['', [Validators.required]]
    });

    this.editForm = this.fb.group({
      PatientId: [0],
      Firstname: ['', [Validators.required]],
      Lastname: ['', [Validators.required]],
      Gender: ['', [Validators.required]],
      Email: ['', [Validators.required, Validators.email]],
      PhoneNo: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11) ,Validators.pattern('^[0-9]*$')]],
      EmergencyPhone: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11), Validators.pattern('^[0-9]*$')]],
      UserAddress: ['', [Validators.required]]
    });
  }

  ngOnInit(): void {
    this.loadAllPatients();
  }

  
  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  loadAllPatients(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.patientService.getAllPatients().subscribe({
      next: (patients) => {
        this.isLoading = false;
        this.patientService.setPatients(patients);
        this.patients = patients;
        this.dataSource.data = patients;
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = error.Message || 'Failed to load patients';
        console.error('Load patients error:', error);
      }
    });
  }

  // --- Create / Edit / Delete logic remains same (only refreshes dataSource instead of dtTrigger) ---
  onCreateSubmit(): void {
    if (this.createForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      const createRequest: CreatePatientRequest = this.createForm.value;

      this.patientService.createPatient(createRequest).subscribe({
        next: (response) => {
          this.isLoading = false;
          if (response.Success) {
            this.successMessage = 'Patient created successfully!';
            this.showCreateForm = false;
            this.createForm.reset();
            this.loadAllPatients();
          } else {
            this.errorMessage = response.Message || 'Failed to create patient';
          }
        },
        error: (error) => {
          this.isLoading = false;
          this.errorMessage = error.Message || 'Failed to create patient';
          console.error('Create patient error:', error);
        }
      });
    } else {
      this.errorMessage = 'Please fill in all fields correctly';
    }
  }

  onEditSubmit(): void {
    if (this.editForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      const editRequest: UpdatePatientRequest = this.editForm.value;

      this.patientService.updatePatient(editRequest).subscribe({
        next: (response) => {
          this.isLoading = false;
          if (response.Success) {
            this.successMessage = 'Patient updated successfully!';
            this.showEditForm = false;
            this.editingPatient = null;
            this.loadAllPatients();
          } else {
            this.errorMessage = response.Message || 'Failed to update patient';
          }
        },
        error: (error) => {
          this.isLoading = false;
          this.errorMessage = 'Failed to update patient';
          console.error('Update patient error:', error);
        }
      });
    } else {
      this.errorMessage = 'Please fill in all fields correctly';
    }
  }

  editPatient(patient: PatientDto): void {
    this.editingPatient = patient;
    this.editForm.patchValue(patient);
    this.showEditForm = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

  deletePatient(patient: PatientDto): void {
    if (!confirm(`Are you sure you want to delete ${patient.Firstname} ${patient.Lastname}?`)) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.patientService.deletePatient(patient.PatientId).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.Success) {
          this.successMessage = 'Patient deleted successfully!';
          this.loadAllPatients();
        } else {
          this.errorMessage = response.Message || 'Failed to delete patient';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to delete patient';
        console.error('Delete patient error:', error);
      }
    });
  }

  showCreatePatientForm(): void {
    this.showCreateForm = true;
    this.showEditForm = false;
    this.createForm.reset();
    this.errorMessage = '';
    this.successMessage = '';
  }

  gotoDashBoard(): void {
    this.router.navigate(['/dashboard']);
  }

  cancelCreate(): void {
    this.showCreateForm = false;
    this.createForm.reset();
  }

  


  cancelEdit(): void {
    this.showEditForm = false;
    this.editingPatient = null;
  }
}
