import { Routes } from '@angular/router';
import { Product } from './product/product';
import { ProductDetails } from './product-details/product-details';
import { ProductForm } from './product-form/product-form';

export const routes: Routes = [
  { path: '', component: Product },
  { path: 'products', component: Product },
  { path: 'products/add', component: ProductForm },
  { path: 'products/edit/:id', component: ProductForm },
  { path: 'products/:id', component: ProductDetails }
];