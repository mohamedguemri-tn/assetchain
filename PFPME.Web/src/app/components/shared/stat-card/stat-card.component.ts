import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-stat-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="card-modern relative overflow-hidden group">
      <!-- Background Ornament -->
      <div class="absolute -right-4 -top-4 h-24 w-24 bg-slate-50 rounded-full transition-transform group-hover:scale-150 duration-500"></div>

      <div class="relative flex items-start justify-between">
        <div>
          <p class="text-sm font-semibold text-slate-500 uppercase tracking-wider mb-1">{{ label }}</p>
          <div class="flex items-baseline gap-2">
            <h3 class="text-2xl font-bold text-slate-900">{{ value }}</h3>
            @if (suffix) {
              <span class="text-slate-500 font-medium text-sm">{{ suffix }}</span>
            }
          </div>

          <!-- Trend Indicator -->
          @if (trend !== undefined) {
            <div class="mt-2 flex items-center gap-1.5">
              <span [class]="trend >= 0 ? 'text-success bg-green-50' : 'text-danger bg-red-50'"
                    class="flex items-center gap-1 px-1.5 py-0.5 rounded text-xs font-bold">
                <i class="fas" [class.fa-arrow-up]="trend >= 0" [class.fa-arrow-down]="trend < 0"></i>
                {{ trend > 0 ? '+' : '' }}{{ trend }}%
              </span>
              <span class="text-xs text-slate-400 font-medium">vs last month</span>
            </div>
          }
        </div>

        <!-- Icon -->
        <div [class]="iconBgClass" class="h-12 w-12 rounded-xl flex items-center justify-center text-xl shadow-sm">
          <i [class]="icon"></i>
        </div>
      </div>

      <!-- Optional Progress Bar -->
      @if (progress !== undefined) {
        <div class="mt-4 pt-4 border-t border-slate-100">
          <div class="flex justify-between text-xs mb-1.5">
            <span class="text-slate-500 font-medium">{{ progressLabel }}</span>
            <span class="text-slate-900 font-bold">{{ progress }}%</span>
          </div>
          <div class="h-1.5 w-full bg-slate-100 rounded-full overflow-hidden">
            <div class="h-full transition-all duration-1000 ease-out" 
                 [style.width.%]="progress"
                 [class]="progressColorClass"></div>
          </div>
        </div>
      }
    </div>
  `
})
export class StatCardComponent {
  @Input() label = 'Stat';
  @Input() value = '0';
  @Input() suffix = '';
  @Input() trend?: number;
  @Input() icon = 'fas fa-chart-bar';
  @Input() iconBgClass = 'bg-brand-50 text-brand-600';
  @Input() progress?: number;
  @Input() progressLabel = 'Completion';
  @Input() progressColorClass = 'bg-brand-600';
}
