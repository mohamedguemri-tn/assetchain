import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-testimonial',
  standalone: true,
  template: `
    <div class="testimonial-card">
      <div class="quote-mark">"</div>
      <p class="testimonial-quote">{{ quote }}</p>
      <div class="testimonial-author">
        <h4>{{ author }}</h4>
        <p>{{ company }}</p>
      </div>
    </div>
  `,
  styles: [`
    .testimonial-card {
      padding: 32px;
      border-radius: 8px;
      background-color: white;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.05);
      position: relative;
      transition: transform 0.3s ease;
    }
    
    .testimonial-card:hover {
      transform: translateY(-8px);
    }
    
    .quote-mark {
      font-size: 64px;
      font-weight: 700;
      color: #0066CC;
      opacity: 0.2;
      position: absolute;
      top: 16px;
      left: 16px;
      line-height: 0.6;
    }
    
    .testimonial-quote {
      font-size: 16px;
      line-height: 1.6;
      color: #555;
      margin-bottom: 24px;
      position: relative;
      z-index: 1;
    }
    
    .testimonial-author {
      border-top: 1px solid #eaeaea;
      padding-top: 16px;
    }
    
    .testimonial-author h4 {
      margin: 0 0 4px 0;
      color: #333;
      font-weight: 600;
    }
    
    .testimonial-author p {
      margin: 0;
      color: #777;
      font-size: 14px;
    }
  `]
})
export class TestimonialComponent {
  @Input() quote: string = '';
  @Input() author: string = '';
  @Input() company: string = '';
}