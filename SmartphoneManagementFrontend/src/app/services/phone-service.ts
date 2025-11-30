import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IPhoneRead } from '../models/phone/IPhoneRead';

@Injectable({
  providedIn: 'root',
})
export class PhoneService {
  apiUrl: string = "http://localhost:5033/api/smartphones";

  constructor(private http: HttpClient){}

  getAllPhones(): Observable<IPhoneRead[]>{
    return this.http.get<IPhoneRead[]>(this.apiUrl);
  }

  
}
