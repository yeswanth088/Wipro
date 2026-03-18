import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Api } from '../../services/api';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  user = {
    name: '',
    email: '',
    password: ''
  };
  
  errorMessage = '';
  showToast = false;
  isLoading = false;

  constructor(private api: Api, private router: Router) {}

  onRegister() {
    if (!this.user.name || !this.user.email || !this.user.password) {
      this.errorMessage = 'Please fill out all required fields.';
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.showToast = false;

    const payload = {
      name: this.user.name,
      email: this.user.email,
      password: this.user.password,
      role: 'User' // default role is User to match backend enum
    };

    this.api.register(payload).subscribe({
      next: (res: any) => {
        this.isLoading = false;
        alert('Account created! Please login.');
        this.showToast = true;
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 1500);
      },
      error: (err: any) => {
        this.isLoading = false;
        this.errorMessage = err.error?.message || err.statusText || 'Registration failed. Please try again.';
        console.error('Registration error', err);
      }
    });
  }
}
