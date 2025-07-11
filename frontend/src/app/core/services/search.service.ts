import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class SearchService {
  private baseUrl = `${environment.apiUrl}/api`;

  constructor(private http: HttpClient) {}

  getLuceneSuggestions(prefix: string, count: number = 10): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/search/suggest`, {
      params: { prefix, count: count.toString() }
    });
  }
}