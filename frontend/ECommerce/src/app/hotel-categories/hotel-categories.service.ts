import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { GetHotelCategories, SaveHotelCategories } from '../urls';

@Injectable({
  providedIn: 'root'
})
export class HotelCategoriesService {


  constructor(private http: HttpClient) { }

    saveHotelCategories(hotelCategories: any): Observable<any> {
        return this.http.post(SaveHotelCategories, hotelCategories, { responseType: 'text' }).pipe(map(response => {
        console.log('Hotel categories saved successfully', response);
        return response;
        }));
    }

    getHotelCategories(): Observable<any> {
        return this.http.get(GetHotelCategories);
    }
}
