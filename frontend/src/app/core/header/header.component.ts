import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-header',
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
  ],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  constructor() { }

  searchQuery = '';
  suggestions: string[] = [];
  cartCount = signal(0);
  highlightedIndex = -1;

  categories = [
    { name: 'Electronics', subcategories: ['Phones', 'Laptops', 'TVs'] },
    { name: 'Home Appliances', subcategories: ['Refrigerators', 'Washing Machines'] },
    { name: 'Fashion', subcategories: ['Men', 'Women', 'Kids'] }
  ];

  onSearchInput() {
    this.suggestions = this.searchQuery.length > 1
      ? ['Laptop', 'Smartphone', 'Camera'].filter(item =>
        item.toLowerCase().includes(this.searchQuery.toLowerCase())
      )
      : [];
  }

  selectSuggestion(s: string) {
    this.searchQuery = s;
    this.suggestions = [];
    this.onSearch();
  }

  onSearch(): void {
    // TODO: Implement search functionality
    console.log('Search functionality will be implemented here');
  }
}
