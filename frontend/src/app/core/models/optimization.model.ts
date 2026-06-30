export type OptimizationStatus = 'Pending' | 'Running' | 'Completed' | 'Failed' | 'InsufficientData';

export interface OptimizationRun {
  id: number;
  farmId: number;
  farmName: string;
  name: string;
  targetIncome: number;
  riskSteps: number;
  cropIds: number[];
  status: OptimizationStatus;
  createdAt: string;
  completedAt?: string;
  errorMessage?: string;
  notes?: string;
}

export interface CropMinAreaConstraint {
  cropId: number;
  minAreaHa: number;
}

export interface CreateOptimizationRunRequest {
  farmId: number;
  name: string;
  targetIncome: number;
  cropIds: number[];
  riskSteps?: number;
  allowMonoculture?: boolean;
  minAreaConstraints?: CropMinAreaConstraint[];
  notes?: string;
}

export interface EfficientFrontier {
  runId: number;
  runName: string;
  points: FrontierPoint[];
}

export interface FrontierPoint {
  id: number;
  solutionNumber: number;
  totalIncome: number;
  riskMeasureH: number;
  meanAbsoluteDeviation: number;
}

export interface OptimizationSolution {
  id: number;
  optimizationRunId: number;
  solutionNumber: number;
  totalIncome: number;
  riskMeasureH: number;
  meanAbsoluteDeviation: number;
  isEfficientFrontier: boolean;
  allocations: SolutionAllocation[];
}

export interface SolutionAllocation {
  id: number;
  cropYear1Id: number;
  cropYear1Name: string;
  cropYear2Id: number;
  cropYear2Name: string;
  areaHa: number;
  netReturnPerHa: number;
  totalNetReturn: number;
  isMonoculture: boolean;
}
