import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductInfo } from '../models/product-info.interface';
import { environment } from '../../../environments/environment.development';
import { Product } from '../models/product.interface';
import { PaginatedResult } from '../models/paginated-result.interface';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private baseUrl = `${environment.apiUrl}/api/products`;

  constructor(private http: HttpClient) { }

  getProduct(id: number): Observable<ProductInfo> {
    return this.http.get<ProductInfo>(`${this.baseUrl}/${id}`);
  }

  getProductsByCategory(categoryId: number): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/category/${categoryId}`);
  }

  searchProducts(searchTerm: string): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/search`, {
      params: { searchTerm }
    });
  }

  searchLuceneProducts(spec: string): Observable<PaginatedResult<Product>> {
    return this.http.get<PaginatedResult<Product>>(`${this.baseUrl}/search/lucene`, {
      params: { spec }
    });
  }

  getFeaturedProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/featured`);
  }
}
