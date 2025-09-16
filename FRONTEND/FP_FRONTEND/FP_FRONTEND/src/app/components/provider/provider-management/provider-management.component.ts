import { AfterViewInit,ViewChild, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { Router } from '@angular/router';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProviderService } from '../../../services/provider.service';
import { NavbarComponent } from '../../navbar/navbar.component';
import { 
  ProviderDto, 
  CreateProviderRequest, 
  UpdateProviderRequest 
} from '../../../models/provider.models';
import { AlphabetsOnlyDirective } from '../../../directives/alphabets-only.directive';

@Component({
  selector: 'app-provider-management',
  standalone: true,
  imports: [CommonModule,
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
  templateUrl: './provider-management.component.html',
  styleUrls: ['./provider-management.component.scss']
})
export class ProviderManagementComponent implements OnInit , AfterViewInit {
  providers: ProviderDto[] = [];
  paginatedProviders: ProviderDto[] = [];
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  dataSource = new MatTableDataSource<ProviderDto>([]);
  displayedColumns: string[] = [
    'FullName',
    'Email',
    'Phone',
    'EmergencyPhone',
    'StartTime',
    'EndTime',
    'BreakStart',
    'BreakEnd',
    'actions'
  ];

  // currentPage = 1;
  // pageSize = 6;

  showCreateForm = false;
  showEditForm = false;
  editingProvider: ProviderDto | null = null;

  createForm: FormGroup;
  editForm: FormGroup;
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  constructor(
    private providerService: ProviderService,
    private fb: FormBuilder,
    private router: Router
  ) {
    
    this.createForm = this.fb.group({
      FirstName: ['', [Validators.required]],
      LastName: ['', [Validators.required]],
      Email: ['', [Validators.required, Validators.email]],
      Phone: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]],
      EmergencyPhone: ['', [Validators.required,Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]]
    });

    
    this.editForm = this.fb.group({
      ProviderId: [0],
      FirstName: ['', [Validators.required]],
      LastName: ['', [Validators.required]],
      Email: ['', [Validators.required, Validators.email]],
      Phone: ['', [Validators.required, Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]],
      EmergencyPhone: ['', [Validators.required,Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]]
    });
  }

  ngOnInit(): void {
    this.loadAllProviders();
  }

    ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
    }

    applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }
  
  // updatePaginatedProviders(): void {
  //   const startIndex = (this.currentPage - 1) * this.pageSize;
  //   const endIndex = startIndex + this.pageSize;
  //   this.paginatedProviders = this.providers.slice(startIndex, endIndex);
  // }

  // changePage(page: number): void {
  //   this.currentPage = page;
  //   this.updatePaginatedProviders();
  // }

  // get totalPages(): number {
  //   return Math.ceil(this.providers.length / this.pageSize);
  // }

  
  loadAllProviders(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.providerService.getAllProviders().subscribe({
      next: (providers) => {
        this.isLoading = false;
        this.providers = providers;
        this.dataSource.data = providers;
        this.providerService.setProviders(providers);
        // this.updatePaginatedProviders();
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to load providers';
        console.error('Load providers error:', error);
      }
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

    const createRequest: CreateProviderRequest = this.createForm.value;
    this.providerService.createProvider(createRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.Success) {
          this.successMessage = 'Provider created successfully!';
          this.showCreateForm = false;
          this.createForm.reset();
          this.loadAllProviders();
        } else {
          this.errorMessage = response.Message || 'Failed to create provider';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to create provider';
        console.error('Create provider error:', error);
      }
    });
  }

  
  onEditSubmit(): void {
    if (!this.editForm.valid) {
      this.errorMessage = 'Please fill in all fields correctly';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const editRequest: UpdateProviderRequest = this.editForm.value;
    this.providerService.updateProvider(editRequest).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.Success) {
          this.successMessage = 'Provider updated successfully!';
          this.showEditForm = false;
          this.editingProvider = null;
          this.loadAllProviders();
        } else {
          this.errorMessage = response.Message || 'Failed to update provider';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to update provider';
        console.error('Update provider error:', error);
      }
    });
  }

 
  editProvider(provider: ProviderDto): void {
    this.editingProvider = provider;
    this.editForm.patchValue({
      ProviderId: provider.ProviderId,
      FirstName: provider.FullName.split(' ')[0] || '',
      LastName: provider.FullName.split(' ')[1] || '',
      Email: provider.Email,
      Phone: provider.Phone,
      EmergencyPhone: provider.EmergencyPhone
    });
    this.showEditForm = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

 
  deleteProvider(provider: ProviderDto): void {
    if (!confirm(`Are you sure you want to delete ${provider.FullName}?`)) return;

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.providerService.deleteProvider(provider.ProviderId).subscribe({
      next: (response) => {
        this.isLoading = false;
        if (response.Success) {
          this.successMessage = 'Provider deleted successfully!';
          this.loadAllProviders();
        } else {
          this.errorMessage = response.Message || 'Failed to delete provider';
        }
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage = 'Failed to delete provider';
        console.error('Delete provider error:', error);
      }
    });
  }

  
  showCreateProviderForm(): void {
    this.showCreateForm = true;
    this.showEditForm = false;
    this.createForm.reset();
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelCreate(): void {
    this.showCreateForm = false;
    this.createForm.reset();
  }

  cancelEdit(): void {
    this.showEditForm = false;
    this.editingProvider = null;
  }

  
  gotoDashBoard(): void {
    this.router.navigate(['/dashboard']);
  }
}
