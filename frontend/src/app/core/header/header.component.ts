import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { Cart } from '../models/cart.interface';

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

  constructor(
    private router: Router,
    private cartService: CartService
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
    // Implement your search suggestions logic here
    // You can now use different APIs based on this.useAlternativeApi
    if (!this.searchQuery.trim()) {
      this.clearSuggestions();
      return;
    }
    
    // Example: Call different suggestion APIs based on the toggle
    if (this.useAlternativeApi) {
      this.getAlternativeApiSuggestions();
    } else {
      this.getDefaultApiSuggestions();
    }
  }

  onApiToggleChange(): void {
    // Save the API preference to localStorage
    localStorage.setItem('useAlternativeApi', JSON.stringify(this.useAlternativeApi));
    
    // Clear current suggestions when switching APIs
    this.clearSuggestions();
    
    // If there's a current search query, refresh suggestions with new API
    if (this.searchQuery.trim()) {
      this.onSearchInput();
    }
    
    // Optional: Emit event or call service to notify other components
    console.log(`Switched to ${this.useAlternativeApi ? 'lucene' : 'default'} API`);
  }

  private getDefaultApiSuggestions(): void {
    // Implement your default API suggestions logic here
    // Example placeholder:
    // this.searchService.getDefaultSuggestions(this.searchQuery)
    //   .subscribe(suggestions => this.suggestions = suggestions);
    
    // For now, just a placeholder
    this.suggestions = [];
  }

  private getAlternativeApiSuggestions(): void {
    // Implement your alternative API suggestions logic here
    // Example placeholder:
    // this.searchService.getAlternativeSuggestions(this.searchQuery)
    //   .subscribe(suggestions => this.suggestions = suggestions);
    
    // For now, just a placeholder
    this.suggestions = [];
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