import { Routes } from '@angular/router';
import { Home } from './home/home';
import { HotelCategories } from './hotel-categories/hotel-categories';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'hotel-categories', component: HotelCategories },
  { path: '**', redirectTo: '' },
];
