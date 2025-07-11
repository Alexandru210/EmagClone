import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductInfo } from '../models/product-info.interface';
import { environment } from '../../../environments/environment.development';
import { Product } from '../models/product.interface';
import { PaginatedResult } from '../models/paginated-result.interface';
import { ProductSpecification } from '../models/product-specification.interface';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private baseUrl = `${environment.apiUrl}/api`;

  constructor(private http: HttpClient) { }

  getProduct(id: number): Observable<ProductInfo> {
    return this.http.get<ProductInfo>(`${this.baseUrl}/products/${id}`);
  }

  getProductsByCategory(categoryId: number): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/products/category/${categoryId}`);
  }

  getAllProducts(): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/products`);
  }

  searchProducts(searchTerm: string): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/products/search`, {
      params: { searchTerm }
    });
  }

  searchLuceneProducts(spec: string): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/products/search/lucene`, {
      params: { spec }
    });
  }

  getFeaturedProducts(): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/products/featured`);
  }

  getProductSpecifications(productId: number): Observable<ProductSpecification[]> {
    return this.http.get<ProductSpecification[]>(`${this.baseUrl}/productSpecification/${productId}`);
  }
}
