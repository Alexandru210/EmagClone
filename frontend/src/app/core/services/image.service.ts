import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class ImageService {
  private baseUrl = `${environment.apiUrl}`;

  constructor(private http: HttpClient) { }

  getImageUrl(fileName: string): string {
    return `${this.baseUrl}/uploads/${fileName}`;
  }
}
