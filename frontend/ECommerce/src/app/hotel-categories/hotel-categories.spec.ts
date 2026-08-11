import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HotelCategories } from './hotel-categories';

describe('HotelCategories', () => {
  let component: HotelCategories;
  let fixture: ComponentFixture<HotelCategories>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HotelCategories],
    }).compileComponents();

    fixture = TestBed.createComponent(HotelCategories);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
