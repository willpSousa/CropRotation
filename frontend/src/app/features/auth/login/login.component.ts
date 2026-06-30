import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule
  ],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private auth   = inject(AuthService);
  private router = inject(Router);
  private fb     = inject(FormBuilder);

  form = this.fb.group({
    name:            [''],
    email:           ['', [Validators.required, Validators.email]],
    password:        ['', /*[Validators.required, Validators.minLength(6)]*/,],
    confirmPassword: ['']
  });

  loading         = signal(false);
  error           = signal('');
  showPass        = signal(false);
  showConfirmPass = signal(false);
  isRegister      = signal(false);

  private readonly passwordMatchValidator = (group: AbstractControl): ValidationErrors | null => {
    const pass    = group.get('password')?.value;
    const confirm = group.get('confirmPassword')?.value;
    return pass && confirm && pass !== confirm ? { passwordsMismatch: true } : null;
  };

  toggleMode() {
    this.isRegister.update(v => !v);
    const confirmCtrl = this.form.get('confirmPassword')!;
    if (this.isRegister()) {
      confirmCtrl.setValidators([Validators.required, Validators.minLength(6)]);
      this.form.addValidators(this.passwordMatchValidator);
    } else {
      confirmCtrl.clearValidators();
      confirmCtrl.reset('');
      this.form.clearValidators();
    }
    confirmCtrl.updateValueAndValidity();
    this.form.updateValueAndValidity();
    this.error.set('');
  }

  submit() {
    if (this.form.invalid) return;
    this.loading.set(true);
    this.error.set('');

    const { email, password, name } = this.form.getRawValue();
    const action = this.isRegister()
      ? this.auth.register({ email: email!, password: password!, name: name ?? '' })
      : this.auth.login({ email: email!, password: password! });

    action.subscribe({
      next: () => this.router.navigate(['/dashboard']),
      error: (err) => {
        this.error.set(err?.message ?? 'Falha na autenticação.');
        this.loading.set(false);
      }
    });
  }
}
