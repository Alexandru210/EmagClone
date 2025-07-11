import { Component, OnInit } from '@angular/core';
import { ProductService } from '../../core/services/product.service';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProductInfo } from '../../core/models/product-info.interface';
import { ImageService } from '../../core/services/image.service';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-product',
  imports: [CommonModule],
  templateUrl: './product.component.html',
  styleUrl: './product.component.scss'
})
export class ProductComponent implements OnInit {
  product!: ProductInfo;
  selectedImageIndex = 0;
  private destroy$ = new Subject<void>();
  

  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private imageService: ImageService) { }

  ngOnInit() {
    let id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.productService.getProduct(+id).subscribe({
        next: (product) => {
          this.product = product;
        },
        error: (err) => {
          console.error('Error fetching product:', err);
        }
      });
    } else {
      console.error('No product ID provided in route');
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  getImageUrl(fileName: string): string {
    return this.imageService.getImageUrl(fileName);
  }

  nextImage(): void {
    if (this.selectedImageIndex < this.product.imageFileNames.length - 1) {
      this.selectedImageIndex++;
    }
  }

  previousImage(): void {
    if (this.selectedImageIndex > 0) {
      this.selectedImageIndex--;
    }
  }

  selectImage(index: number): void {
    this.selectedImageIndex = index;
  }

  get averageRating(): number {
    if (!this.product?.reviews || this.product.reviews.length === 0) {
      return 0;
    }
    
    const total = this.product.reviews.reduce((sum, review) => sum + review.rating, 0);
    return total / this.product.reviews.length;
  }

  addToCart() {
    // TODO: Implement cart functionality
    console.log('Adding to cart:', this.product);
  }
  
  addToFavorites() {
    // TODO: Implement favorites functionality
    console.log('Adding to favorites:', this.product);
  }
}
