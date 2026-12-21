import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Campaign, CampaignStatus, CreateCampaign } from './models/campaign.model';
import { CampaignService } from './services/campaign.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html'
})
export class AppComponent implements OnInit {
  private readonly campaignService = inject(CampaignService);

  campaigns: Campaign[] = [];
  loading = false;
  error = '';
  success = '';
  filter = 'TODAS';
  showForm = false;
  consumeAmounts: Record<number, number> = {};

  form: CreateCampaign = {
    nom: '',
    pressupostTotal: 1000,
    dataInici: new Date().toISOString().slice(0, 10),
    dataFi: ''
  };

  readonly statuses = CampaignStatus;

  ngOnInit(): void {
    this.loadCampaigns();
  }

  get activeCount(): number {
    return this.campaigns.filter(c => c.estat === CampaignStatus.ACTIVA).length;
  }

  get totalBudget(): number {
    return this.campaigns.reduce((sum, c) => sum + c.pressupostTotal, 0);
  }

  get consumedBudget(): number {
    return this.campaigns.reduce((sum, c) => sum + c.pressupostConsumit, 0);
  }

  get filteredCampaigns(): Campaign[] {
    if (this.filter === 'TODAS') return this.campaigns;
    return this.campaigns.filter(c => c.estat === this.filter);
  }

  loadCampaigns(): void {
    this.loading = true;
    this.error = '';
    const status = this.filter === 'TODAS' ? undefined : this.filter as CampaignStatus;
    this.campaignService.getAll(status).subscribe({
      next: data => { this.campaigns = data; this.loading = false; },
      error: err => {
        this.error = this.getError(err, 'No se pudieron cargar las campañas. Comprueba que la API está iniciada.');
        this.loading = false;
      }
    });
  }

  createCampaign(): void {
    this.error = '';
    this.success = '';
    if (!this.form.nom.trim() || this.form.nom.trim().length < 3) {
      this.error = 'El nombre debe tener al menos 3 caracteres.';
      return;
    }
    if (this.form.pressupostTotal <= 0) {
      this.error = 'El presupuesto debe ser mayor que cero.';
      return;
    }
    if (!this.form.dataInici || !this.form.dataFi || this.form.dataFi <= this.form.dataInici) {
      this.error = 'La fecha de fin debe ser posterior a la fecha de inicio.';
      return;
    }

    this.campaignService.create({
      ...this.form,
      nom: this.form.nom.trim()
    }).subscribe({
      next: () => {
        this.success = 'Campaña creada correctamente.';
        this.showForm = false;
        this.form = { nom: '', pressupostTotal: 1000, dataInici: new Date().toISOString().slice(0, 10), dataFi: '' };
        this.loadCampaigns();
      },
      error: err => this.error = this.getError(err, 'No se pudo crear la campaña.')
    });
  }

  setStatus(campaign: Campaign, status: CampaignStatus): void {
    this.error = '';
    this.success = '';
    this.campaignService.changeStatus(campaign.id, status).subscribe({
      next: () => { this.success = 'Estado actualizado.'; this.loadCampaigns(); },
      error: err => this.error = this.getError(err, 'No se pudo cambiar el estado.')
    });
  }

  consume(campaign: Campaign): void {
    const amount = this.consumeAmounts[campaign.id];
    if (!amount || amount <= 0) {
      this.error = 'Introduce un importe superior a cero.';
      return;
    }
    this.error = '';
    this.campaignService.consume(campaign.id, amount).subscribe({
      next: () => {
        this.success = 'Presupuesto consumido correctamente.';
        this.consumeAmounts[campaign.id] = 0;
        this.loadCampaigns();
      },
      error: err => this.error = this.getError(err, 'No se pudo consumir el presupuesto.')
    });
  }

  remaining(c: Campaign): number {
    return Math.max(0, c.pressupostTotal - c.pressupostConsumit);
  }

  statusLabel(status: CampaignStatus): string {
    const labels: Record<CampaignStatus, string> = {
      [CampaignStatus.ESBORRANY]: 'Borrador',
      [CampaignStatus.ACTIVA]: 'Activa',
      [CampaignStatus.PAUSADA]: 'Pausada',
      [CampaignStatus.FINALITZADA]: 'Finalizada'
    };
    return labels[status];
  }

  trackById(_index: number, campaign: Campaign): number {
    return campaign.id;
  }

  private getError(err: any, fallback: string): string {
    return err?.error?.message || err?.error?.title || fallback;
  }
}