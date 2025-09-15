import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { BillService } from '../../../services/bill.service';
import { BillDto, CreateBillRequest, UpdateBillRequest } from '../../../models/bill.models';

@Component({
  selector: 'app-bill',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatTableModule, MatButtonModule, RouterModule],
  templateUrl: './bill.component.html',
  styleUrls: ['./bill.component.scss']
})
export class BillComponent implements OnInit {
  billForm: FormGroup;
  bill: BillDto | null = null;
  visitId!: number;
  isUpdateMode = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private fb: FormBuilder,
    private billService: BillService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.billForm = this.fb.group({
      VisitId: [null, Validators.required]
    });
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['visitId']) {
        this.visitId = +params['visitId'];
        this.billForm.patchValue({ VisitId: this.visitId });
        this.loadBill();
      }
    });
  }

  loadBill(): void {
    this.billService.getBillByVisitId(this.visitId).subscribe({
      next: (bill) => {
        this.bill = bill;
        this.isUpdateMode = !!bill;
      },
      error: () => { this.isUpdateMode = false; }
    });
  }

  submitBill(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isUpdateMode && this.bill) {
      const request: UpdateBillRequest = { BillId: this.bill.BillId };
      this.billService.updateBill(request).subscribe({
        next: (res) => {
          if (res.Success) this.successMessage = res.Message;
          else this.errorMessage = res.Message;
          this.loadBill();
        },
        error: () => this.errorMessage = 'Failed to update bill'
      });
    } else {
      const request: CreateBillRequest = { VisitId: this.visitId };
      this.billService.createBill(request).subscribe({
        next: (res) => {
          if (res.Success) this.successMessage = res.Message;
          else this.errorMessage = res.Message;
          this.loadBill();
        },
        error: () => this.errorMessage = 'Failed to create bill'
      });
    }
  }

  finalizeBill(): void {
    if (!this.bill) return;
    this.billService.finalizeBill(this.bill.BillId).subscribe({
      next: (res) => {
        if (res.Success) this.successMessage = res.Message;
        else this.errorMessage = res.Message;
        this.loadBill();
      },
      error: () => this.errorMessage = 'Failed to finalize bill'
    });
  }

  manageLineItems(): void {
    if (this.bill) {
      this.router.navigate(['/bill-line-item-management'], { queryParams: { billId: this.bill.BillId } });
    }
  }
}
