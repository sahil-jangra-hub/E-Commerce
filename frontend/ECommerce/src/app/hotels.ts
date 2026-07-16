export interface Hotel {
  id?: number | string;
  name: string;
  description: string;
  price: number;
  location: string;
  phoneNumber: string;
  imageUrl?: string;
}