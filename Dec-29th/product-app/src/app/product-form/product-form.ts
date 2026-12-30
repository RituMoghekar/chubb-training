import { Component, OnInit, inject } from '@angular/core';
import {
  ReactiveFormsModule,
  FormBuilder,
  Validators
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ProductService } from '../services/product';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css'
})
export class ProductForm implements OnInit {

  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);

  productId: number | null = null;
  errorMessage = '';

  productForm = this.fb.nonNullable.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    category: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0.01)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    thumbnail: [
      '',
      [
        Validators.required,
        Validators.pattern(/^https?:\/\/.+/)
      ]
    ]
  });

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.productId = Number(id);

      this.productService.getProduct(this.productId).subscribe({
        next: (product) => {
          this.productForm.patchValue(product);
        },
        error: (err) => {
          this.errorMessage = err.status === 404
            ? 'Product not found.'
            : 'Unable to load product.';
        }
      });
    }
  }

  saveProduct() {

    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const product = this.productForm.getRawValue();

    if (this.productId !== null) {

      this.productService.updateProduct(
        this.productId,
        { id: this.productId, ...product }
      ).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => {
          this.errorMessage = 'Unable to update product.';
        }
      });

    } else {

      this.productService.addProduct(product).subscribe({
        next: () => this.router.navigate(['/products']),
        error: () => {
          this.errorMessage = 'Unable to add product.';
        }
      });
    }
  }

  cancel() {
    this.router.navigate(['/products']);
  }
}