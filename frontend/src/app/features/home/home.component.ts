import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ProductService } from '../../core/services/product.service';
import { CategoryService } from '../../core/services/category.service';
import { Product } from '../../core/models/product.interface';
import { Category } from '../../core/models/category.interface';
import { ImageService } from '../../core/services/image.service';
import { CartService } from '../../core/services/cart.service';

interface ProductGroup {
  categoryName: string;
  products: Product[];
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  featuredProducts: Product[] = [];
  groupedProducts: ProductGroup[] = [];

  carouselImages = [
    { url: 'carousel1.png', alt: 'Special Offers', title: 'Summer Sale', subtitle: 'Up to 50% off on selected items' },
    { url: 'carousel2.png', alt: 'New Arrivals', title: 'New Tech', subtitle: 'Latest gadgets and devices' },
    { url: 'carousel3.png', alt: 'Limited Time', title: 'Flash Deals', subtitle: '24-hour special prices' }
  ];
  currentSlide = 0;

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService,
    private imageService: ImageService,
    private router: Router,
    private cartService: CartService,
  ) { }

  ngOnInit() {
    this.loadFeaturedProducts();
    this.loadAndGroupProducts();
    this.startCarousel();
  }

  private loadFeaturedProducts(): void {
    this.productService.getFeaturedProducts().subscribe({
      next: products => this.featuredProducts = products,
      error: err => console.error('Error loading featured products:', err)
    });
  }

  private loadAndGroupProducts(): void {
    forkJoin({
      categories: this.categoryService.getAllCategories(),
      allProducts: this.productService.getAllProducts()
    }).subscribe({
      next: ({ categories, allProducts }) => {
        // Build category lookup
        const categoryMap = new Map<number, string>();
        categories.forEach((cat: Category) => categoryMap.set(cat.categoryId, cat.name));

        // Group products by category name
        const grouping = new Map<string, Product[]>();
        allProducts.items.forEach((prod: Product) => {
          const catName = categoryMap.get(prod.categoryId!) ?? 'Uncategorized';
          if (!grouping.has(catName)) {
            grouping.set(catName, []);
          }
          grouping.get(catName)!.push(prod);
        });

        // Convert to array for *ngFor
        this.groupedProducts = Array.from(grouping.entries()).map(
          ([categoryName, products]) => ({ categoryName, products })
        );
      },
      error: err => console.error('Error loading products or categories:', err)
    });
  }

  /** Carousel controls **/
  nextSlide(): void {
    this.currentSlide = (this.currentSlide + 1) % this.carouselImages.length;
  }

  prevSlide(): void {
    this.currentSlide = (this.currentSlide - 1 + this.carouselImages.length) % this.carouselImages.length;
  }

  setSlide(index: number): void {
    this.currentSlide = index;
  }

  private startCarousel(): void {
    setInterval(() => this.nextSlide(), 5000);
  }

  /** trackBy functions for performance **/
  trackByCategory(_: number, group: ProductGroup): string {
    return group.categoryName;
  }

  trackByProduct(_: number, product: Product): number {
    return product.categoryId!;
  }

  getImageUrl(fileName: string): string {
    return this.imageService.getImageUrl(fileName);
  }

  goToProduct(productId: number): void {
    this.router.navigate(['/product', productId]);
  }

  addToCart(product: Product, event: Event): void {
    event.stopPropagation();
    this.cartService.addToCart(product);
  }
}
