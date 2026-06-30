import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Farm, CreateFarmRequest } from '../models/farm.model';

@Injectable({ providedIn: 'root' })
export class FarmService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api/v1/farms`;

  getAll(): Observable<Farm[]> {
    return this.http.get<Farm[]>(this.base);
  }

  getById(id: number): Observable<Farm> {
    return this.http.get<Farm>(`${this.base}/${id}`);
  }

  create(req: CreateFarmRequest): Observable<Farm> {
    return this.http.post<Farm>(this.base, req);
  }

  update(id: number, req: CreateFarmRequest): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, req);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
