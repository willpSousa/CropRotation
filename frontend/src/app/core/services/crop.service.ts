import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Crop, CropHistoricalData, CreateCropRequest, AddHistoricalDataRequest, UpdateHistoricalDataRequest, ImportCropsResult, RotationYieldAdjustment, AddRotationAdjustmentRequest, UpdateRotationAdjustmentRequest } from '../models/crop.model';

@Injectable({ providedIn: 'root' })
export class CropService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api/v1/crops`;

  getAll(activeOnly = true): Observable<Crop[]> {
    return this.http.get<Crop[]>(this.base, {
      params: new HttpParams().set('activeOnly', activeOnly)
    });
  }

  getById(id: number): Observable<Crop> {
    return this.http.get<Crop>(`${this.base}/${id}`);
  }

  create(req: CreateCropRequest): Observable<Crop> {
    return this.http.post<Crop>(this.base, req);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }

  getHistory(cropId: number): Observable<CropHistoricalData[]> {
    return this.http.get<CropHistoricalData[]>(`${this.base}/${cropId}/history`);
  }

  addHistory(cropId: number, req: AddHistoricalDataRequest): Observable<CropHistoricalData> {
    return this.http.post<CropHistoricalData>(`${this.base}/${cropId}/history`, req);
  }

  updateHistory(cropId: number, historyId: number, req: UpdateHistoricalDataRequest): Observable<CropHistoricalData> {
    return this.http.put<CropHistoricalData>(`${this.base}/${cropId}/history/${historyId}`, req);
  }

  deleteHistory(cropId: number, historyId: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${cropId}/history/${historyId}`);
  }

  importFromExcel(file: File): Observable<ImportCropsResult> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<ImportCropsResult>(`${this.base}/import`, formData);
  }

  downloadImportTemplate(): Observable<Blob> {
    return this.http.get(`${this.base}/import/template`, { responseType: 'blob' });
  }

  getRotationAdjustments(cropId: number): Observable<RotationYieldAdjustment[]> {
    return this.http.get<RotationYieldAdjustment[]>(`${this.base}/${cropId}/rotation-adjustments`);
  }

  addRotationAdjustment(cropId: number, req: AddRotationAdjustmentRequest): Observable<RotationYieldAdjustment> {
    return this.http.post<RotationYieldAdjustment>(`${this.base}/${cropId}/rotation-adjustments`, req);
  }

  updateRotationAdjustment(cropId: number, adjId: number, req: UpdateRotationAdjustmentRequest): Observable<RotationYieldAdjustment> {
    return this.http.put<RotationYieldAdjustment>(`${this.base}/${cropId}/rotation-adjustments/${adjId}`, req);
  }

  deleteRotationAdjustment(cropId: number, adjId: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${cropId}/rotation-adjustments/${adjId}`);
  }
}
