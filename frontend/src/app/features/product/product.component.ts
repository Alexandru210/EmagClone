import { Component, OnInit, OnDestroy } from '@angular/core';
import { ProductService } from '../../core/services/product.service';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProductInfo } from '../../core/models/product-info.interface';
import { ImageService } from '../../core/services/image.service';
import { CartService } from '../../core/services/cart.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { Product } from '../../core/models/product.interface';
import { ProductSpecification } from '../../core/models/product-specification.interface'

@Component({
  selector: 'app-product',
  imports: [CommonModule],
  templateUrl: './product.component.html',
  styleUrl: './product.component.scss'
})
export class ProductComponent implements OnInit, OnDestroy {
  product!: ProductInfo;
  specifications: ProductSpecification[] = [];
  selectedImageIndex = 0;
  quantity = 1;
  isAddingToCart = false;
  addToCartSuccess = false;
  private destroy$ = new Subject<void>();
  
  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private imageService: ImageService,
    private cartService: CartService
  ) { }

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

      this.loadProductSpecifications(+id);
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

  // Specifications methods
  loadProductSpecifications(productId: number): void {
    this.productService.getProductSpecifications(productId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (specifications) => {
          this.specifications = specifications.sort((a, b) => a.displayOrder - b.displayOrder);
        },
        error: (err) => {
          console.error('Error fetching product specifications:', err);
        }
      });
  }

  // Quantity control methods
  incrementQuantity(): void {
    this.quantity++;
  }

  decrementQuantity(): void {
    if (this.quantity > 1) {
      this.quantity--;
    }
  }

  onQuantityChange(event: any): void {
    const value = parseInt(event.target.value, 10);
    if (!isNaN(value) && value >= 1) {
      this.quantity = value;
    } else {
      this.quantity = 1;
    }
  }

  // Convert ProductInfo to Product interface for cart
  private convertToCartProduct(): Product {
    return {
      id: this.product.id,
      name: this.product.name,
      price: this.product.price,
      imageFileName: this.product.imageFileNames && this.product.imageFileNames.length > 0 
        ? this.getImageUrl(this.product.imageFileNames[0]) 
        : '/assets/images/no-image.jpg', // fallback image
    };
  }

  addToCart(): void {
    if (!this.product) {
      console.error('No product available to add to cart');
      return;
    }

    this.isAddingToCart = true;
    this.addToCartSuccess = false;

    try {
      const cartProduct = this.convertToCartProduct();
      this.cartService.addToCart(cartProduct, this.quantity);
      
      // Show success feedback
      this.addToCartSuccess = true;
      this.isAddingToCart = false;
      
      // Reset success message after 3 seconds
      setTimeout(() => {
        this.addToCartSuccess = false;
      }, 3000);

      console.log(`Added ${this.quantity} of "${this.product.name}" to cart`);
      
      // Reset quantity to 1 after adding to cart
      this.quantity = 1;
      
    } catch (error) {
      console.error('Error adding product to cart:', error);
      this.isAddingToCart = false;
    }
  }
  
  addToFavorites(): void {
    // TODO: Implement favorites functionality
    console.log('Adding to favorites:', this.product);
  }

  // Get current cart count for this product
  getCartQuantity(): number {
    return this.cartService.getCartItems()
      .find(item => item.product.id === this.product?.id)?.quantity || 0;
  }

  // Check if product is in cart
  isInCart(): boolean {
    return this.getCartQuantity() > 0;
  }
}