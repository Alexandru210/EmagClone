import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { CartComponent } from './features/cart/cart.component';
import { FavoritesComponent } from './features/favorites/favorites.component';
import { AccountComponent } from './features/account/account.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'cart', component: CartComponent },
  { path: 'favorites', component: FavoritesComponent},
  { path: 'account', component: AccountComponent },
  { path: '**', redirectTo: '', pathMatch: 'full' }
];
