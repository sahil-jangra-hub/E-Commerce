import { Component } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { AmenitiesList, bedType, roomCategory } from './room-category-details';
import { CommonModule } from '@angular/common';
import { HotelCategoriesService } from './hotel-categories.service';
import { HotelDetails } from '../hotel-details/hotel-details';
import { HotlDetailService } from '../hotel-details/hotl-detail.services';

@Component({
  selector: 'app-hotel-categories',
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './hotel-categories.html',
  styleUrls: ['./hotel-categories.css'],
})
export class HotelCategories {
  roomCategoryList = roomCategory;
  bedTypeList = bedType;
  amenitiesList = AmenitiesList;

  hotelCategories: FormGroup = new FormGroup({
    roomCategory: new FormControl(roomCategory),
    bedType: new FormControl(bedType),
    amenities: new FormArray([]),
    price: new FormControl(0),
  });

  constructor(private hotelCategoriesService: HotelCategoriesService, private hotelDetails: HotlDetailService) {
    this.amenitiesList.forEach(() => {
      (this.hotelCategories.get('amenities') as FormArray).push(new FormControl(false));
    });
  }

  get amenitiesControls() {
    return this.hotelCategories.get('amenities') as FormArray;
  }

  onSubmit(): void {
    const selectedAmenities = this.amenitiesControls.controls
      .map((control, index) => control.value ? this.amenitiesList[index].name : null)
      .filter(Boolean);

    const payload = {
      id: '0',
      ...this.hotelCategories.value,
      amenities: selectedAmenities,
      hotelId: this.hotelDetails.hotelID,
    };

    this.hotelCategoriesService.saveHotelCategories(payload).subscribe({
      next: (response) => {
        console.log('Form submitted with payload:', payload);
      },
      error: (error) => {
        console.error('Error submitting form:', error);
      }
    });

  }
}
