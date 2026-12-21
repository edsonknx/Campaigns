export enum CampaignStatus {
  ESBORRANY = 'ESBORRANY',
  ACTIVA = 'ACTIVA',
  PAUSADA = 'PAUSADA',
  FINALITZADA = 'FINALITZADA'
}

export interface Campaign {
  id: number;
  nom: string;
  pressupostTotal: number;
  pressupostConsumit: number;
  dataInici: string;
  dataFi: string;
  estat: CampaignStatus;
}

export interface CreateCampaign {
  nom: string;
  pressupostTotal: number;
  dataInici: string;
  dataFi: string;
}