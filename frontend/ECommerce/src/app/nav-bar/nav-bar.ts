import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { HotelDetails } from '../hotel-details/hotel-details';

@Component({
  selector: 'app-nav-bar',
  standalone: true,
  imports: [CommonModule, HotelDetails],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.css',
})
export class NavBar {}
