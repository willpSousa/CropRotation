export interface Crop {
  id: number;
  name: string;
  code: string;
  description?: string;
  isActive: boolean;
}

export interface CropHistoricalData {
  id: number;
  cropId: number;
  year: number;
  safra: string;
  uf: string;
  yieldKgPerHa: number;
  pricePerKg: number;
  costPerHa: number;
  netReturnPerHa: number;
}

export interface CreateCropRequest {
  name: string;
  code: string;
  description?: string;
}

export interface AddHistoricalDataRequest {
  year: number;
  safra: string;
  uf: string;
  yieldKgPerHa: number;
  pricePerKg: number;
  costPerHa: number;
}

export interface UpdateHistoricalDataRequest {
  safra: string;
  yieldKgPerHa: number;
  pricePerKg: number;
  costPerHa: number;
}

export interface ImportCropsResult {
  cropsCreated: number;
  cropsUpdated: number;
  historicalDataAdded: number;
  historicalDataUpdated: number;
  errors: string[];
  adjustmentsAdded: number;
  adjustmentsUpdated: number;
}

export interface RotationYieldAdjustment {
  id: number;
  followingCropId: number;
  precedingCropId: number | null;
  yieldFactor: number;
}

export interface AddRotationAdjustmentRequest {
  precedingCropId: number | null;
  yieldFactor: number;
}

export interface UpdateRotationAdjustmentRequest {
  yieldFactor: number;
}
