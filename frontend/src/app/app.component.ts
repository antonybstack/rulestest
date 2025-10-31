import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { DecimalPipe } from '@angular/common';

interface DiscountRecommendation {
  ruleName: string;
  discountRate: number;
  description: string;
}

interface DiscountEvaluationResponse {
  appliedDiscountRate: number;
  message: string;
  matchedRecommendations: DiscountRecommendation[];
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DecimalPipe],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  private readonly http = inject(HttpClient);
  private readonly fb = inject(FormBuilder);

  readonly title = 'Rules Engine Discount Evaluator';
  readonly apiBaseUrl = 'http://localhost:5184';

  readonly form = this.fb.group({
    customerType: ['VIP', Validators.required],
    orderTotal: [500, [Validators.required, Validators.min(0)]],
    hasLoyaltySubscription: [true],
    completedOrders: [5, [Validators.required, Validators.min(0)]]
  });

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly result = signal<DiscountEvaluationResponse | null>(null);

  readonly canSubmit = computed(() => this.form.valid && !this.isLoading());

  async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<DiscountEvaluationResponse>(
          `${this.apiBaseUrl}/api/discount/evaluate`,
          this.form.getRawValue()
        )
      );
      this.result.set(response);
    } catch (error) {
      console.error('Failed to evaluate discount rules', error);
      this.errorMessage.set('Unable to reach the API. Check that the backend is running on http://localhost:5184.');
    } finally {
      this.isLoading.set(false);
    }
  }

  reset(): void {
    this.form.reset({
      customerType: 'VIP',
      orderTotal: 500,
      hasLoyaltySubscription: true,
      completedOrders: 5
    });
    this.result.set(null);
    this.errorMessage.set(null);
  }
}
