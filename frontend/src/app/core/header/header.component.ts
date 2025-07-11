import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged, filter, map, switchMap, takeUntil } from 'rxjs/operators';
import { Cart } from '../models/cart.interface';
import { SearchService } from '../services/search.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit, OnDestroy {
  searchQuery = '';
  suggestions: string[] = [];
  highlightedIndex = -1;
  cart: Cart = { items: [], totalItems: 0, totalPrice: 0 };
  useAlternativeApi = false;

  private destroy$ = new Subject<void>();
  private input$ = new Subject<string>();

  constructor(
    private router: Router,
    private cartService: CartService,
    private searchService: SearchService
  ) {}

  ngOnInit(): void {
    // Subscribe to cart changes
    this.cartService.cart$
      .pipe(takeUntil(this.destroy$))
      .subscribe(cart => {
        this.cart = cart;
      });

    // Load saved API preference from localStorage
    const savedApiPreference = localStorage.getItem('useAlternativeApi');
    if (savedApiPreference !== null) {
      this.useAlternativeApi = JSON.parse(savedApiPreference);
    }

    this.input$.pipe(
      map(q => q.trim()),
      filter(q => q.length > 0),
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(q => this.searchService.getLuceneSuggestions(q)),
      takeUntil(this.destroy$)
    ).subscribe(
      suggestions => {
        this.suggestions = suggestions;
        this.highlightedIndex = -1;
      },
      () => this.clearSuggestions()
    );

    console.log(this.suggestions)
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  onSearch(): void {
    if (this.searchQuery.trim()) {
      this.router.navigate(['/search'], { 
        queryParams: { 
          q: this.searchQuery.trim(),
          api: this.useAlternativeApi ? 'lucene' : 'default' 
        } 
      });
      this.clearSuggestions();
    }
  }

  onSearchInput(): void {
    if (!this.searchQuery.trim()) {
      this.clearSuggestions();
      return;
    }
    this.input$.next(this.searchQuery);
  }

  onApiToggleChange(): void {
    localStorage.setItem('useAlternativeApi', JSON.stringify(this.useAlternativeApi));
    this.clearSuggestions();
    if (this.searchQuery.trim()) this.input$.next(this.searchQuery);
  }

  selectSuggestion(suggestion: string): void {
    this.searchQuery = suggestion;
    this.clearSuggestions();
    this.onSearch();
  }

  private clearSuggestions(): void {
    this.suggestions = [];
    this.highlightedIndex = -1;
  }

  // Getter for cart count - now reactive
  get cartCount(): number {
    return this.cart.totalItems;
  }

  // Method to get cart total price
  get cartTotal(): number {
    return this.cart.totalPrice;
  }

  // Method to check if cart has items
  get hasCartItems(): boolean {
    return this.cart.totalItems > 0;
  }

  // Navigate to cart
  goToCart(): void {
    this.router.navigate(['/cart']);
  }

  // Navigate to account
  goToAccount(): void {
    this.router.navigate(['/account']);
  }

  // Navigate to favorites
  goToFavorites(): void {
    this.router.navigate(['/favorites']);
  }

  // Navigate to home
  goToHome(): void {
    this.router.navigate(['/']);
  }
}