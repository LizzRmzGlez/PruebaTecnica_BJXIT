import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent {
  mensaje = 'Bienvenido';
  IdRol = Number(localStorage.getItem('IdRol'));
  constructor(private router: Router) { }

  navigateTo(path: string): void {
    this.router.navigate([`/${path}`]);
  }
}
