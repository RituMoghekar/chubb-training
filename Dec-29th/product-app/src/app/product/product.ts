import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProductService } from '../services/product';
import { Product as ProductModel } from '../models/product';

@Component({
  selector: 'app-product',
  imports: [RouterLink],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product implements OnInit {

  private productService = inject(ProductService);

  products = signal<ProductModel[]>([]);
  errorMessage = signal('');

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.productService.getProducts().subscribe({
      next: (data) => {
        console.log('API Response:', data);
        this.products.set(data);
        this.errorMessage.set('');
      },
      error: (err) => {
        console.error(err);
        this.errorMessage.set('Unable to load products.');
      }
    });
  }

  deleteProduct(id: number) {
    if (!confirm('Delete this product?')) return;

    this.productService.deleteProduct(id).subscribe({
      next: () => this.loadProducts(),
      error: () => {
        this.errorMessage.set('Unable to delete product.');
      }
    });
  }
}