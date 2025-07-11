import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subject, takeUntil } from 'rxjs';
import { CartService } from '../../core/services/cart.service';
import { Cart } from '../../core/models/cart.interface';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ImageService } from '../../core/services/image.service';

@Component({
  selector: 'app-cart',
  imports: [CommonModule],
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.scss']
})
export class CartComponent implements OnInit, OnDestroy {
  cart: Cart = { items: [], totalItems: 0, totalPrice: 0 };
  isLoading = false;
  private destroy$ = new Subject<void>();

  constructor(
    private cartService: CartService,
    private router: Router,
    private imageService: ImageService,
  ) {}

  ngOnInit(): void {
    this.cartService.cart$
      .pipe(takeUntil(this.destroy$))
      .subscribe(cart => {
        this.cart = cart;
      });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity >= 0) {
      this.cartService.updateQuantity(productId, quantity);
    }
  }

  removeItem(productId: number): void {
    this.cartService.removeFromCart(productId);
  }

  clearCart(): void {
    this.cartService.clearCart();
  }

  incrementQuantity(productId: number): void {
    const item = this.cart.items.find(item => item.product.id === productId);
    if (item) {
      this.updateQuantity(productId, item.quantity + 1);
    }
  }

  decrementQuantity(productId: number): void {
    const item = this.cart.items.find(item => item.product.id === productId);
    if (item && item.quantity > 1) {
      this.updateQuantity(productId, item.quantity - 1);
    }
  }

  onQuantityChange(productId: number, event: any): void {
    const quantity = parseInt(event.target.value, 10);
    if (!isNaN(quantity) && quantity >= 0) {
      this.updateQuantity(productId, quantity);
    }
  }

  proceedToCheckout(): void {
    this.clearCart();
    this.goToCheckout();
  }

  goToCheckout(): void {
    this.router.navigate(['/checkout']);
  }

  getImageUrl(fileName: string): string {
    return this.imageService.getImageUrl(fileName);
  }

  goToProduct(productId: number): void {
    this.router.navigate(['/product', productId]);
  }
}