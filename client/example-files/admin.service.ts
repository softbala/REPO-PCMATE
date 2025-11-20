import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
@Injectable({providedIn:'root'})
export class AdminService {
  constructor(private http: HttpClient) {}
  login(username:string, password:string){ return this.http.post('/api/admin/login', { username, password }); }
}
