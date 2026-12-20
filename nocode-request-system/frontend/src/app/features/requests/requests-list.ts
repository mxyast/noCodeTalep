import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-requests-list',
  template: `
    <div style="padding: 1.5rem">
      <h2>Talepler</h2>
      <p>Hoş geldin, <strong>{{ auth.user()?.fullName }}</strong> ({{ auth.role() }})</p>
      <p>Faz 3 ve 4'te gerçek talep listesi burada olacak.</p>
    </div>
  `
})
export class RequestsList {
  readonly auth = inject(AuthService);
}