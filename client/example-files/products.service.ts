import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({providedIn:'root'})
export class ProductsService {
  constructor(private http: HttpClient) {}
  list() { return this.http.get('/api/products'); }
}
