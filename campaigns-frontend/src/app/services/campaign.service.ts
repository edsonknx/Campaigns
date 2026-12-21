import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Campaign, CampaignStatus, CreateCampaign } from '../models/campaign.model';

@Injectable({ providedIn: 'root' })
export class CampaignService {
  private readonly http = inject(HttpClient);

  // Ajusta el puerto si tu API .NET utiliza uno diferente.
  private readonly apiUrl = 'http://localhost:5080/campaigns';

  getAll(status?: CampaignStatus): Observable<Campaign[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.http.get<Campaign[]>(this.apiUrl, { params });
  }

  create(data: CreateCampaign): Observable<Campaign> {
    return this.http.post<Campaign>(this.apiUrl, data);
  }

  changeStatus(id: number, status: CampaignStatus): Observable<unknown> {
    return this.http.patch(`${this.apiUrl}/${id}/status`, { status });
  }

  consume(id: number, amount: number): Observable<unknown> {
    return this.http.post(`${this.apiUrl}/${id}/consume`, { amount });
  }
}