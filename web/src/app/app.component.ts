import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { environment } from '../environments/environment';

@Component({
  selector: 'app-root', standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './app.component.html', styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {
  email = 'priya.shah@contoso.com';
  goal = 'Review oncology scheduling board';
  instruction = 'Capture screenshot and summarize blockers';
  session: any = null;
  busy = signal(false);
  error = signal('');
  apiOnline = signal<boolean | null>(null);
  constructor(private http: HttpClient) {}
  ngOnInit() {
    this.http.get(environment.apiBaseUrl + '/health', { responseType: 'text' }).subscribe({
      next: () => this.apiOnline.set(true), error: () => this.apiOnline.set(false)
    });
  }
  start() {
    this.busy.set(true); this.error.set('');
    this.http.post(environment.apiBaseUrl + '/api/sessions', { operatorEmail: this.email, goal: this.goal }).subscribe({
      next: s => { this.session = s; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  step() {
    if (!this.session) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/sessions/${this.session.id}/steps`, { instruction: this.instruction }).subscribe({
      next: s => { this.session = s; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  checkout() {
    if (!this.session) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/sessions/${this.session.id}/checkout`, {}).subscribe({
      next: (r: any) => { this.session = { ...this.session, state: r.state, paymentId: r.payment?.paymentId }; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
  statusLabel(status: any): string {
    const map: any = {0:'Queued',1:'Running',2:'AwaitingPayment',3:'Completed',4:'Failed',
      Queued:'Queued',Running:'Running',AwaitingPayment:'AwaitingPayment',Completed:'Completed',Failed:'Failed'};
    return map[status] ?? String(status ?? '');
  }

  confirm() {
    if (!this.session) return;
    this.busy.set(true);
    this.http.post(environment.apiBaseUrl + `/api/sessions/${this.session.id}/confirm-payment`, {}).subscribe({
      next: s => { this.session = s; this.busy.set(false); },
      error: e => { this.error.set(e.message || 'Failed'); this.busy.set(false); }
    });
  }
}
