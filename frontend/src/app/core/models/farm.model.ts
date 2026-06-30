export interface Farm {
  id: number;
  userId: number;
  name: string;
  totalAreaHa: number;
  uf: string;
  location?: string;
  createdAt: string;
}

export interface CreateFarmRequest {
  name: string;
  totalAreaHa: number;
  uf: string;
  location?: string;
}

export interface UpdateFarmRequest {
  name: string;
  totalAreaHa: number;
  uf: string;
  location?: string;
}
