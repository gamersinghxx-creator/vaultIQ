export interface IdeaVersion {
  id: number;
  versionNumber: number;
  snapshotJson: string;
  createdAt: string;
}

export interface GeneratedIdea {
  id: string;
  title: string;
  shortDescription: string;
  detailedDescription: string;
  category: string;
  difficultyLevel: number;
  startupCostMin: number;
  startupCostMax: number;
  revenueModel: string;
  techStackJson: string;
  opportunityScore: number;
  marketDemandScore: number;
  competitionScore: number;
  trendScore: number;
  profitPotentialScore: number;
  generatedAt: string;
  versions?: IdeaVersion[];
}

export interface GenerateIdeasRequest {}

export interface RefineIdeaRequest {
  feedback: string;
}
