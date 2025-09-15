import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { BillLineItemService } from '../../../../services/bill-line-item.service';
import { BillLineItemDto, CreateBillLineItemRequest, UpdateBillLineItemRequest } from '../../../../models/bill.models';

@Component({
  selector: 'app-bill-line-item',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatTableModule, MatButtonModule],
  templateUrl: './bill-line-item.component.html',
  styleUrls: ['./bill-line-item.component.scss']
})
export class BillLineItemComponent implements OnInit {
  billId!: number;
  lineItems: BillLineItemDto[] = [];
  form: FormGroup;
  isUpdateMode = false;
  editingLineItemId: number | null = null;
  errorMessage = '';
  successMessage = '';
  billFinalized = false;

  constructor(private fb: FormBuilder, private route: ActivatedRoute, private lineItemService: BillLineItemService) {
    this.form = this.fb.group({
      Description: ['', Validators.required],
      Quantity: [1, Validators.required],
      UnitPrice: [0, Validators.required]
    });
  }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['billId']) {
        this.billId = +params['billId'];
        this.loadLineItems();
      }
    });
  }

  loadLineItems(): void {
    this.lineItemService.getLineItemsByBillId(this.billId).subscribe({
      next: items => { this.lineItems = items; this.billFinalized = false; },
      error: () => this.errorMessage = 'Failed to load line items'
    });
  }

  onSubmit(): void {
    if (!this.form.valid || this.billFinalized) return;

    if (this.isUpdateMode && this.editingLineItemId) {
      const request: UpdateBillLineItemRequest = { LineItemId: this.editingLineItemId, ...this.form.value };
      this.lineItemService.updateLineItem(request).subscribe({
        next: () => { this.successMessage = 'Line item updated'; this.resetForm(); this.loadLineItems(); },
        error: () => this.errorMessage = 'Failed to update line item'
      });
    } else {
      const request: CreateBillLineItemRequest = { BillId: this.billId, ...this.form.value };
      this.lineItemService.createLineItem(request).subscribe({
        next: () => { this.successMessage = 'Line item added'; this.resetForm(); this.loadLineItems(); },
        error: () => this.errorMessage = 'Failed to add line item'
      });
    }
  }

  editLineItem(item: BillLineItemDto): void {
    if (this.billFinalized) return;
    this.isUpdateMode = true;
    this.editingLineItemId = item.LineItemId;
    this.form.patchValue({ Description: item.Description, Quantity: item.Quantity, UnitPrice: item.UnitPrice });
  }

  resetForm(): void {
    this.form.reset({ Description: '', Quantity: 1, UnitPrice: 0 });
    this.isUpdateMode = false;
    this.editingLineItemId = null;
  }

  getTotal(item: BillLineItemDto): number {
    return item.Quantity * item.UnitPrice;
  }
}
