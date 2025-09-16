import { Component, OnInit, AfterViewInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { VisitService } from '../../services/visit.service';
import { VisitDto, CreateVisitRequest, UpdateVisitRequest } from '../../models/visit.models';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { ActivatedRoute } from '@angular/router';
import { Router } from '@angular/router';
import { BillService } from '../../services/bill.service';
import { NavbarComponent } from '../navbar/navbar.component';

@Component({
  selector: 'app-visit',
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
    NavbarComponent
  ],
  templateUrl: './visit.component.html',
  styleUrls: ['./visit.component.scss']
})
export class VisitComponent implements OnInit, AfterViewInit {
  visits: VisitDto[] = [];
  createForm: FormGroup;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  
  isUpdateMode = false;
  editingVisitId: number | null = null;

  dataSource = new MatTableDataSource<VisitDto>([]);
  displayedColumns: string[] = ['VisitId', 'AppointmentId', 'Notes', 'IsFinalized', 'Actions'];

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private fb: FormBuilder,
    private visitService: VisitService,
    private billService: BillService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.createForm = this.fb.group({
      AppointmentId: [null, Validators.required],
      Notes: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadVisits();

    
    this.route.queryParams.subscribe(params => {
      if (params['appointmentId']) {
        this.createForm.patchValue({ AppointmentId: params['appointmentId'] });
      }

      if (params['visitId']) {
        this.isUpdateMode = true;
        this.editingVisitId = +params['visitId'];
        this.loadVisitForUpdate(params['appointmentId']);
      }
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  

  loadVisits(): void {
    this.isLoading = true;
    this.visitService.getAllVisits().subscribe({
      next: (visits) => {
        this.isLoading = false;
        this.visits = visits;
        this.dataSource.data = visits;
      },
      error: () => {
        this.isLoading = false;
        this.errorMessage = 'Failed to load visits';
      }
    });
  }
   
  
  


  loadVisitForUpdate(appointmentId: number): void {
    this.visitService.getVisitByAppointmentId(appointmentId).subscribe({
      next: (visit) => {
        if (visit) {
          this.createForm.patchValue({
            AppointmentId: visit.AppointmentId,
            Notes: visit.Notes
          });
        }
      },
      error: () => {
        this.errorMessage = 'Failed to load visit for editing';
      }
    });
  }

  onCreateSubmit(): void {
    if (!this.createForm.valid) {
      this.errorMessage = 'Please fill in all fields';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isUpdateMode && this.editingVisitId) {
     
      const request: UpdateVisitRequest = {
        VisitId: this.editingVisitId,
        Notes: this.createForm.value.Notes
      };

      this.visitService.updateVisit(request).subscribe({
        next: (response) => {
          this.isLoading = false;
          if (response.Success) {
            this.successMessage = response.Message;
            this.resetForm();
            this.loadVisits();
          } else {
            this.errorMessage = response.Message;
          }
        },
        error: (response) => {
          this.isLoading = false;
          this.errorMessage = response.Message;
        }
      });
    } else {
      
      const request: CreateVisitRequest = this.createForm.value;

      this.visitService.createVisit(request).subscribe({
        next: (response) => {
          this.isLoading = false;
          if (response.Success) {
            this.successMessage = response.Message;
            this.resetForm();
            this.loadVisits();
          } else {
            this.errorMessage = response.Message;
          }
        },
        error: (response) => {
          this.isLoading = false;
          this.errorMessage = response.Message;
        }
      });
    }
  }

  finalizeVisit(visit: VisitDto): void {
    this.visitService.finalizeVisit(visit.VisitId).subscribe({
      next: (response) => {
        if (response.Success) {
          this.successMessage = response.Message;
          this.loadVisits();
        } else {
          this.errorMessage = response.Message;
        }
      },
      error: (response) => {
        this.errorMessage = response.Message;
      }
    });
  }

  resetForm(): void {
    this.createForm.reset();
    this.isUpdateMode = false;
    this.editingVisitId = null;
  }

   gotoBill(visit: VisitDto): void {
    this.router.navigate(['/bill-management'], {
      queryParams: { visitId: visit.VisitId }
    });
  }

  gotoDashBoard(): void {
    this.router.navigate(['/dashboard']);
  }

  gotoAppointments(): void {
    this.router.navigate(['/appointment-management']);
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }
}
