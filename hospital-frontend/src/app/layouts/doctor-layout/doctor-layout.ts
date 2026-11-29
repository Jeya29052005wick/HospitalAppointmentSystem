import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-doctor-layout',
  imports: [RouterOutlet],
  template: `
    <div class="layout">
      <aside class="sidebar">
        <h2>Doctor Portal</h2>
      </aside>

      <main class="content">
        <router-outlet></router-outlet>
      </main>
    </div>
  `,
  styles: [`
    .layout {
      display: flex;
      min-height: 100vh;
    }

    .sidebar {
      width: 240px;
      padding: 24px;
      background: #111827;
      color: white;
    }

    .content {
      flex: 1;
      padding: 30px;
      background: #f3f4f6;
    }
  `]
})
export class DoctorLayoutComponent {}