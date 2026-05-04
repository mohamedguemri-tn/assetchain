import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-features-card',
  standalone: true,
  template: `
    <div class="feature-card">
      <div class="feature-icon">{{ icon }}</div>
      <h3 class="feature-title">{{ title }}</h3>
      <p class="feature-description">{{ description }}</p>
    </div>
  `,
  styles: [`
    .feature-card {
      padding: 32px;
      border-radius: 8px;
      background-color: white;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
      transition: transform 0.3s ease, box-shadow 0.3s ease;
    }
    
    .feature-card:hover {
      transform: translateY(-8px);
      box-shadow: 0 12px 24px rgba(0, 0, 0, 0.1);
    }
    
    .feature-icon {
      font-size: 36px;
      margin-bottom: 16px;
    }
    
    .feature-title {
      font-size: 20px;
      margin-top: 0;
      margin-bottom: 12px;
      color: #333;
    }
    
    .feature-description {
      color: #666;
      line-height: 1.5;
      margin: 0;
    }
  `]
})
export class FeaturesCardComponent {
  @Input() title: string = '';
  @Input() description: string = '';
  @Input() icon: string = '';
}