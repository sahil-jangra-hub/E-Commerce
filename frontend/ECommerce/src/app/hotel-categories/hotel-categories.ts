import { Component } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { AmenitiesList, bedType, roomCategory } from './room-category-details';
import { CommonModule } from '@angular/common';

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
    RoomCategory: new FormControl(roomCategory),
    BedType: new FormControl(bedType),
    Amenities: new FormArray([]),
    Price: new FormControl(0),
  });

  constructor() {
    this.amenitiesList.forEach(() => {
      (this.hotelCategories.get('Amenities') as FormArray).push(new FormControl(false));
    });
  }

  get amenitiesControls() {
    return this.hotelCategories.get('Amenities') as FormArray;
  }

  onSubmit(): void {
    const selectedAmenities = this.amenitiesControls.controls
      .map((control, index) => control.value ? this.amenitiesList[index].name : null)
      .filter(Boolean);

    const payload = {
      ...this.hotelCategories.value,
      Amenities: selectedAmenities,
    };
    console.log('Form submitted with payload:', payload);

  }
}
