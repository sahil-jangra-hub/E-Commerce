import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { SaveHotelDetails } from '../urls';

@Injectable({
  providedIn: 'root',
})
export class HotlDetailService {
  hotelID: string = '';
  constructor(private http: HttpClient) {}

  saveHotelDetails(hotelDetails: any): Observable<any> {
    return this.http.post(SaveHotelDetails, hotelDetails, { responseType: 'text' }).pipe(tap(response => {
      console.log('Hotel details saved successfully', response);
      this.hotelID = response;
      return response;
    }));
  }
}
