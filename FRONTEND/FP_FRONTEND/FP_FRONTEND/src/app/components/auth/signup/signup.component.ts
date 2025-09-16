import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { SignupRequest } from '../../../models/auth.models';
import { AlphabetsOnlyDirective } from '../../../directives/alphabets-only.directive';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, AlphabetsOnlyDirective],
  templateUrl: './signup.component.html',
  styleUrl: './signup.component.scss'
})
export class SignupComponent {
  signupForm: FormGroup;
  isLoading = false;
  errorMessage = '';
  successMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    private fb: FormBuilder
  ) {
    this.signupForm = this.fb.group({
      Firstname: ['', [Validators.required]],
      Lastname: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required,Validators.maxLength(11),Validators.minLength(11),Validators.pattern('^[0-9]*$')]],
      address: ['', [Validators.required]],
      Role: ['staff', [Validators.required]],
      PasswordHash: ['', [Validators.required, Validators.minLength(6)]],
      ConfirmPassword: ['', [Validators.required,Validators.minLength(6) ]]
    }, { validators: this.passwordMatchValidator });
  }

  private passwordMatchValidator(control: AbstractControl): {[key: string]: any} | null {
    const password = control.get('PasswordHash');
    const confirmPassword = control.get('ConfirmPassword');
    
    if (password && confirmPassword && password.value !== confirmPassword.value) {
      return { 'passwordMismatch': true };
    }
    return null;
  }

  onSubmit(): void {
    if (this.signupForm.valid) {
      this.isLoading = true;
      this.errorMessage = '';
      this.successMessage = '';

      const signupRequest: SignupRequest = {
        ...this.signupForm.value,
        RoleId: this.signupForm.value.Role === 'admin' ? 1 : 2
      };

      this.authService.signup(signupRequest).subscribe({
        next: (response) => {
          this.isLoading = false;
          if (response.Success) {
            this.successMessage = 'Account created successfully! You can now login.';
            setTimeout(() => {
              this.router.navigate(['/login']);
            }, 2000);
          } else {
            this.errorMessage = response.Message || 'Signup failed';
          }
        },
        error: (error) => {
          this.isLoading = false;
          this.errorMessage = 'Signup failed. Please try again.';
          console.error('Signup error:', error);
        }
      });
    } else {
      this.errorMessage = 'Please fill in all fields correctly';
    }
  }

  navigateToLogin(): void {
    this.router.navigate(['/login']);
  }
}