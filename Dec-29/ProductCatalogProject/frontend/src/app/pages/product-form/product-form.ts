import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './product-form.html'
})
export class ProductForm implements OnInit {
  private fb = inject(FormBuilder);
  private service = inject(ProductService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  id = Number(this.route.snapshot.paramMap.get('id')) || 0;
  error = '';
  saving = false;

  form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(150)]],
    description: [''],
    category: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    thumbnail: ['', [Validators.required, Validators.pattern(/^https?:\/\/.+/i)]]
  });

  ngOnInit(): void {
    if (this.id) {
      this.service.getById(this.id).subscribe({
        next: p => this.form.patchValue(p),
        error: () => this.error = 'Product not found.'
      });
    }
  }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving = true;
    const value = this.form.getRawValue();
    if (this.id) {
      const product: Product = { id: this.id, ...value };
      this.service.update(this.id, product).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => { this.error = 'Could not update product.'; this.saving = false; }
      });
    } else {
      this.service.create(value).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => { this.error = 'Could not create product.'; this.saving = false; }
      });
    }
  }
}
