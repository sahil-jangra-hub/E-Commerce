import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { NavBar } from '../nav-bar/nav-bar';
import { Hotel } from '../hotels';
import { HotelService } from '../hotel/hotel.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, NavBar],
  templateUrl: './home.html',
  styleUrls: ['./home.css'],
})
export class Home implements OnInit {
  featuredHotels: Hotel[] = [];
  loading = true;
  errorMessage = '';

  constructor(private hotelService: HotelService) {}

  ngOnInit(): void {
    // this.hotelService.getHotels().subscribe({
    //   next: (hotels) => {
    //     this.featuredHotels = hotels.slice(0, 3);
    //     this.loading = false;
    //   },
    //   error: () => {
    //     this.errorMessage = 'Could not load featured stays right now.';
    //     this.loading = false;
    //   },
    // });
  }
}