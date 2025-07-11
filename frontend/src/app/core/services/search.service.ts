import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { map, switchMap, catchError } from 'rxjs/operators';

// Interfaces
export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  originalPrice?: number;
  imageUrl: string;
  stock: number;
  isFavorite?: boolean;
  category?: string;
  brand?: string;
  rating?: number;
}

export interface SearchResponse {
  products: Product[];
  totalResults: number;
  currentPage: number;
  totalPages: number;
  pageSize: number;
}

export interface SearchParams {
  searchTerm: string;
  page: number;
  pageSize: number;
  category?: string;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  sortOrder?: 'asc' | 'desc';
}

// Default API Response Interface
interface DefaultApiResponse {
  products: any[];
  totalResults: number;
  currentPage: number;
  totalPages: number;
  pageSize: number;
}

// Alternative API Response Interface
interface AlternativeApiResponse {
  data: any[];
  total: number;
  page: number;
  limit: number;
  hasMore?: boolean;
  filters?: any;
}

@Injectable({
  providedIn: 'root'
})
export class SearchService {
  private readonly defaultApiUrl = 'http://localhost:5043/api/Products/search';
  private readonly alternativeApiUrl = 'http://localhost:5044/api/AlternativeSearch'; // Replace with your actual alternative API URL

  constructor(private http: HttpClient) {}

  // Main search method that switches between APIs
  search(params: SearchParams, useAlternativeApi: boolean = false): Observable<SearchResponse> {
    return useAlternativeApi 
      ? this.searchWithAlternativeApi(params)
      : this.searchWithDefaultApi(params);
  }

  // Search with default API (your existing API)
  private searchWithDefaultApi(params: SearchParams): Observable<SearchResponse> {
    const httpParams = new HttpParams()
      .set('searchTerm', params.searchTerm)
      .set('page', params.page.toString())
      .set('pageSize', params.pageSize.toString());

    return this.http.get<DefaultApiResponse>(this.defaultApiUrl, { params: httpParams })
      .pipe(
        map(response => ({
          products: this.transformDefaultApiProducts(response.products),
          totalResults: response.totalResults,
          currentPage: response.currentPage,
          totalPages: response.totalPages,
          pageSize: response.pageSize
        })),
        catchError(error => {
          console.error('Default API search error:', error);
          return of({
            products: [],
            totalResults: 0,
            currentPage: 1,
            totalPages: 0,
            pageSize: params.pageSize
          });
        })
      );
  }

  // Search with alternative API
  private searchWithAlternativeApi(params: SearchParams): Observable<SearchResponse> {
    // Adjust these parameters based on your alternative API's expected format
    const httpParams = new HttpParams()
      .set('query', params.searchTerm)
      .set('page', params.page.toString())
      .set('limit', params.pageSize.toString())
      .set('category', params.category || '')
      .set('minPrice', params.minPrice?.toString() || '')
      .set('maxPrice', params.maxPrice?.toString() || '')
      .set('sortBy', params.sortBy || '')
      .set('sortOrder', params.sortOrder || '');

    return this.http.get<AlternativeApiResponse>(this.alternativeApiUrl, { params: httpParams })
      .pipe(
        map(response => ({
          products: this.transformAlternativeApiProducts(response.data),
          totalResults: response.total,
          currentPage: response.page,
          totalPages: Math.ceil(response.total / response.limit),
          pageSize: response.limit
        })),
        catchError(error => {
          console.error('Alternative API search error:', error);
          return of({
            products: [],
            totalResults: 0,
            currentPage: 1,
            totalPages: 0,
            pageSize: params.pageSize
          });
        })
      );
  }

  // Transform default API products to our Product interface
  private transformDefaultApiProducts(apiProducts: any[]): Product[] {
    return apiProducts.map(apiProduct => ({
      id: apiProduct.id,
      name: apiProduct.name,
      description: apiProduct.description,
      price: apiProduct.price,
      originalPrice: apiProduct.originalPrice,
      imageUrl: apiProduct.imageUrl,
      stock: apiProduct.stock,
      isFavorite: apiProduct.isFavorite || false,
      category: apiProduct.category,
      brand: apiProduct.brand,
      rating: apiProduct.rating
    }));
  }

  // Transform alternative API products to our Product interface
  private transformAlternativeApiProducts(apiProducts: any[]): Product[] {
    return apiProducts.map(apiProduct => ({
      id: apiProduct.id || apiProduct.productId || apiProduct.itemId,
      name: apiProduct.name || apiProduct.title || apiProduct.productName,
      description: apiProduct.description || apiProduct.summary || apiProduct.details,
      price: apiProduct.price || apiProduct.cost || apiProduct.amount,
      originalPrice: apiProduct.originalPrice || apiProduct.listPrice || apiProduct.msrp,
      imageUrl: apiProduct.imageUrl || apiProduct.image || apiProduct.thumbnail || apiProduct.picture,
      stock: apiProduct.stock || apiProduct.quantity || apiProduct.available || 0,
      isFavorite: apiProduct.isFavorite || apiProduct.favorited || false,
      category: apiProduct.category || apiProduct.categoryName || apiProduct.type,
      brand: apiProduct.brand || apiProduct.manufacturer || apiProduct.vendor,
      rating: apiProduct.rating || apiProduct.score || apiProduct.reviewScore || 0
    }));
  }

  // Get search suggestions - can also be API-specific
  getSearchSuggestions(query: string, useAlternativeApi: boolean = false): Observable<string[]> {
    if (!query.trim()) {
      return of([]);
    }

    const suggestionsUrl = useAlternativeApi 
      ? `${this.alternativeApiUrl}/suggestions`
      : `${this.defaultApiUrl}/suggestions`;

    const httpParams = new HttpParams()
      .set(useAlternativeApi ? 'query' : 'searchTerm', query)
      .set('limit', '5');

    return this.http.get<string[]>(suggestionsUrl, { params: httpParams })
      .pipe(
        catchError(error => {
          console.error('Search suggestions error:', error);
          return of([]);
        })
      );
  }

  // Get categories for filtering
  getCategories(useAlternativeApi: boolean = false): Observable<string[]> {
    const categoriesUrl = useAlternativeApi 
      ? `${this.alternativeApiUrl}/categories`
      : `${this.defaultApiUrl}/categories`;

    return this.http.get<string[]>(categoriesUrl)
      .pipe(
        catchError(error => {
          console.error('Categories fetch error:', error);
          return of([]);
        })
      );
  }

  // Get price ranges for filtering
  getPriceRanges(useAlternativeApi: boolean = false): Observable<{min: number, max: number}> {
    const priceRangeUrl = useAlternativeApi 
      ? `${this.alternativeApiUrl}/price-range`
      : `${this.defaultApiUrl}/price-range`;

    return this.http.get<{min: number, max: number}>(priceRangeUrl)
      .pipe(
        catchError(error => {
          console.error('Price range fetch error:', error);
          return of({min: 0, max: 1000});
        })
      );
  }
}