import { ChangeDetectorRef, Component, NgZone } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Hotel } from '../hotels';
import { CommonModule } from '@angular/common';
import { HotlDetailService } from './hotl-detail.services';
import { Router } from '@angular/router';

@Component({
  selector: 'app-hotel-details',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './hotel-details.html',
  styleUrl: './hotel-details.css',
})
export class HotelDetails {
  imagePreview: string | null = null;

  constructor(private ngZone: NgZone, private cdr: ChangeDetectorRef, 
    private hotelService: HotlDetailService, private route: Router) {}

  form = new FormGroup({
    id: new FormControl(0),
    name: new FormControl(''),
    description: new FormControl(''),
    location: new FormControl(''),
    phoneNumber: new FormControl(''),
    image: new FormControl(''),
  });

  onSubmit(): void{
    this.route.navigate(['/hotel-categories']);
  }

  onFileSelected(event: Event): void {
    const fileInput = event.target as HTMLInputElement;

    if (fileInput.files && fileInput.files.length > 0) {
      const file = fileInput.files[0];
      const reader = new FileReader();

      reader.onload = () => {
        this.ngZone.run(() => {
          const previewUrl = reader.result as string;
          this.imagePreview = previewUrl;
          this.form.patchValue({ image: previewUrl });
          this.cdr.detectChanges();
        });
      };

      reader.readAsDataURL(file);
    }
  }
}

