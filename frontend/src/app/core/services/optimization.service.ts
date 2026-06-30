import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  OptimizationRun, CreateOptimizationRunRequest,
  EfficientFrontier, OptimizationSolution
} from '../models/optimization.model';

@Injectable({ providedIn: 'root' })
export class OptimizationService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api/v1/optimizationruns`;

  getAll(farmId?: number): Observable<OptimizationRun[]> {
    let params = new HttpParams();
    if (farmId) params = params.set('farmId', farmId);
    return this.http.get<OptimizationRun[]>(this.base, { params });
  }

  getById(id: number): Observable<OptimizationRun> {
    return this.http.get<OptimizationRun>(`${this.base}/${id}`);
  }

  create(req: CreateOptimizationRunRequest): Observable<OptimizationRun> {
    return this.http.post<OptimizationRun>(this.base, req);
  }

  run(id: number): Observable<EfficientFrontier> {
    return this.http.post<EfficientFrontier>(`${this.base}/${id}/run`, {});
  }

  getEfficientFrontier(runId: number): Observable<EfficientFrontier> {
    return this.http.get<EfficientFrontier>(`${this.base}/${runId}/frontier`);
  }

  getSolution(solutionId: number): Observable<OptimizationSolution> {
    return this.http.get<OptimizationSolution>(`${this.base}/solutions/${solutionId}`);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
