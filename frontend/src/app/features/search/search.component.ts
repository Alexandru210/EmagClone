import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, Observable, of } from 'rxjs';
import { takeUntil, debounceTime, distinctUntilChanged, switchMap, catchError } from 'rxjs/operators';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.interface';
import { ImageService } from '../../core/services/image.service';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.scss']
})
export class SearchComponent implements OnInit, OnDestroy {
  searchQuery = '';
  products: Product[] = [];
  totalCount = 0;
  currentPage = 1;
  totalPages = 1;
  pageSize = 12;
  isLoading = false;
  error = '';
  isUsingAlternativeApi = false;
  
  private destroy$ = new Subject<void>();

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private imageService: ImageService,
  ) {}

  ngOnInit(): void {
    this.route.queryParams
      .pipe(takeUntil(this.destroy$))
      .subscribe(params => {
        this.searchQuery = params['q'] || '';
        this.isUsingAlternativeApi = params['api'] === 'lucene';
        this.currentPage = parseInt(params['page']) || 1;
        this.pageSize = parseInt(params['pageSize']) || 12;
        
        if (this.searchQuery) {
          this.performSearch();
        }
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  performSearch(): void {
    if (!this.searchQuery.trim()) {
      this.products = [];
      this.totalCount = 0;
      return;
    }

    this.isLoading = true;
    this.error = '';

    if(this.isUsingAlternativeApi) {
      this.searchLuceneProducts();
    }
    else {
      this.searchProducts();
    }
    this.isLoading = false;
  }

  private searchProducts(): void {
    this.productService.searchProducts(this.searchQuery).subscribe({
      next: (result) => {
        this.products = result.items;
        this.totalCount = result.totalCount;
        this.totalPages = result.totalPages;
      },
      error: (err) => {
        console.error('Error fetching products:', err);
      }
    });
  }

  private searchLuceneProducts(): void {
    this.productService.searchLuceneProducts(this.searchQuery).subscribe({
      next: (result) => {
        this.products = result.items;
        this.totalCount = result.totalCount;
        this.totalPages = result.totalPages;
      },
      error: (err) => {
        console.error('Error fetching products:', err);
      }
    });
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
    this.updateUrlAndSearch();
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.updateUrlAndSearch();
    }
  }

  getVisiblePages(): number[] {
    const delta = 2;
    const range = [];
    const rangeWithDots = [];

    for (let i = Math.max(2, this.currentPage - delta);
         i <= Math.min(this.totalPages - 1, this.currentPage + delta);
         i++) {
      range.push(i);
    }

    if (this.currentPage - delta > 2) {
      rangeWithDots.push(1, -1);
    } else {
      rangeWithDots.push(1);
    }

    rangeWithDots.push(...range);

    if (this.currentPage + delta < this.totalPages - 1) {
      rangeWithDots.push(-1, this.totalPages);
    } else {
      rangeWithDots.push(this.totalPages);
    }

    return rangeWithDots.filter(page => page !== -1);
  }

  private updateUrlAndSearch(): void {
    const queryParams = {
      q: this.searchQuery,
      api: this.isUsingAlternativeApi ? 'lucene' : 'default',
      page: this.currentPage,
      pageSize: this.pageSize
    };

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams,
      queryParamsHandling: 'merge'
    });
  }

  toggleApiAndSearch(): void {
    this.isUsingAlternativeApi = !this.isUsingAlternativeApi;
    this.currentPage = 1;
    this.updateUrlAndSearch();
  }

  retrySearch(): void {
    this.performSearch();
  }

  goToProduct(productId: number): void {
    this.router.navigate(['/product', productId]);
  }

  addToCart(product: Product, event: Event): void {
    event.stopPropagation();
    // Implement your cart service logic here
    console.log('Adding to cart:', product);
    // this.cartService.addToCart(product);
  }

  // toggleFavorite(product: Product, event: Event): void {
  //   event.stopPropagation();
  //   product.isFavorite = !product.isFavorite;
  //   // Implement your favorites service logic here
  //   console.log('Toggle favorite:', product);
  //   // this.favoritesService.toggleFavorite(product);
  // }

  getImageUrl(fileName: string): string {
    console.log(this.imageService.getImageUrl(fileName));
    return this.imageService.getImageUrl(fileName);
  }

  onImageError(event: any): void {
    event.target.src = 'assets/images/no-image.png';
  }
}