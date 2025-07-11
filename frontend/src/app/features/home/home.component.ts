import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product } from '../../core/models/product.interface';
import { Category } from '../../core/models/category.interface';
import { CategoryService } from '../../core/services/category.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  featuredProducts: Product[] = [];
  allProducts: Product[] = [];
  categories: string[] = [];
  categoryMap: Map<number, Category> = new Map();
  
  carouselImages = [
    { url: 'carousel1.png', alt: 'Special Offers', title: 'Summer Sale', subtitle: 'Up to 50% off on selected items' },
    { url: 'carousel2.png', alt: 'New Arrivals', title: 'New Tech', subtitle: 'Latest gadgets and devices' },
    { url: 'carousel3.png', alt: 'Limited Time', title: 'Flash Deals', subtitle: '24-hour special prices' }
  ];
  currentSlide = 0;

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService
  ) { }

  ngOnInit() {
    this.loadFeaturedProducts();
    this.loadAllProducts();
    this.startCarousel();
  }

  loadCategories() {
    this.categoryService.getAllCategories().subscribe({
      next: (categories) => {
        categories.forEach(category => {
          this.categoryMap.set(category.categoryId, category);
        });
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  loadFeaturedProducts() {
    this.productService.getFeaturedProducts().subscribe({
      next: (products) => {
        this.featuredProducts = products;
      },
      error: (error) => {
        console.error('Error loading featured products:', error);
      }
    });
  }

  loadAllProducts() {
    this.productService.getAllProducts().subscribe({
      next: (result) => {
        this.allProducts = result.items;
      },
      error: (error) => {
        console.error('Error loading all products:', error);
      }
    });
  }

  nextSlide() {
    this.currentSlide = (this.currentSlide + 1) % this.carouselImages.length;
  }

  prevSlide() {
    this.currentSlide = (this.currentSlide - 1 + this.carouselImages.length) % this.carouselImages.length;
  }

  setSlide(index: number) {
    this.currentSlide = index;
  }

  private startCarousel() {
    setInterval(() => {
      this.nextSlide();
    }, 5000); // Change slide every 5 seconds
  }
}