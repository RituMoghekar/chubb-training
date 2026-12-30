import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../services/product';
import { Product } from '../models/product';

@Component({
  selector: 'app-product-details',
  imports: [RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.css'
})
export class ProductDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private productService = inject(ProductService);

  product = signal<Product | null>(null);
  errorMessage = signal('');
  loading = signal(true);

  ngOnInit() {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.errorMessage.set('Invalid product ID.');
      this.loading.set(false);
      return;
    }

    this.productService.getProduct(id).subscribe({

      next: (data) => {
        console.log('Selected Product:', data);
        this.product.set(data);
        this.loading.set(false);
      },

      error: (err) => {
        console.error(err);

        this.errorMessage.set(
          err.status === 404
            ? 'Product not found.'
            : 'Unable to load product details.'
        );

        this.loading.set(false);
      }

    });
  }
}