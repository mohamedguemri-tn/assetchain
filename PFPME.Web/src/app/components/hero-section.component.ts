//import { Component } from '@angular/core';
//import { RouterLink } from '@angular/router';

//@Component({
//  selector: 'app-hero-section',
//  standalone: true,
//  imports: [RouterLink],
//  template: `
//    <section class="hero-section">
//      <div class="hero-content">
//        <h1 class="hero-title">Financing Solutions for Growing Businesses</h1>
//        <p class="hero-subtitle">Access the capital you need to take your SME to the next level</p>
//        <div class="hero-buttons">
//          <a routerLink="/auth/register" class="primary-button">Get Started</a>
//          <a routerLink="/financing" class="secondary-button">Explore Solutions</a>
//        </div>
//      </div>
//      <div class="hero-image">
//        <div class="image-placeholder">
//          <!-- Image would be placed here in a real implementation -->
//          <div class="abstract-shape"></div>
//          <div class="abstract-shape"></div>
//          <div class="abstract-shape"></div>
//        </div>
//      </div>
//    </section>
//  `,
//  styles: [`
//    .hero-section {
//      display: flex;
//      align-items: center;
//      padding: 80px 16px;
//      min-height: 80vh;
//      background: linear-gradient(135deg, #f0f7ff 0%, #e6f0ff 100%);
//    }
    
//    .hero-content {
//      flex: 1;
//      max-width: 600px;
//    }
    
//    .hero-title {
//      font-size: 48px;
//      font-weight: 700;
//      color: #333;
//      margin-bottom: 24px;
//      line-height: 1.2;
//    }
    
//    .hero-subtitle {
//      font-size: 20px;
//      color: #555;
//      margin-bottom: 32px;
//      line-height: 1.5;
//    }
    
//    .hero-buttons {
//      display: flex;
//      gap: 16px;
//      flex-wrap: wrap;
//    }
    
//    .primary-button {
//      background-color: #0066CC;
//      color: white;
//      font-weight: 600;
//      padding: 16px 32px;
//      border-radius: 4px;
//      text-decoration: none;
//      transition: background-color 0.2s ease, transform 0.2s ease;
//    }
    
//    .primary-button:hover {
//      background-color: #004999;
//      transform: translateY(-2px);
//    }
    
//    .secondary-button {
//      background-color: transparent;
//      color: #0066CC;
//      font-weight: 600;
//      padding: 15px 31px;
//      border-radius: 4px;
//      text-decoration: none;
//      border: 1px solid #0066CC;
//      transition: background-color 0.2s ease, transform 0.2s ease;
//    }
    
//    .secondary-button:hover {
//      background-color: rgba(0, 102, 204, 0.1);
//      transform: translateY(-2px);
//    }
    
//    .hero-image {
//      flex: 1;
//      display: flex;
//      justify-content: center;
//      align-items: center;
//    }
    
//    .image-placeholder {
//      position: relative;
//      width: 100%;
//      max-width: 500px;
//      height: 400px;
//      border-radius: 8px;
//      background-color: rgba(255, 255, 255, 0.5);
//      box-shadow: 0 8px 32px rgba(0, 102, 204, 0.1);
//      overflow: hidden;
//    }
    
//    .abstract-shape {
//      position: absolute;
//      border-radius: 50%;
//      opacity: 0.6;
//    }
    
//    .abstract-shape:nth-child(1) {
//      width: 200px;
//      height: 200px;
//      background: linear-gradient(135deg, #0066CC, #00AAFF);
//      top: 50px;
//      left: 50px;
//      animation: float 8s ease-in-out infinite;
//    }
    
//    .abstract-shape:nth-child(2) {
//      width: 150px;
//      height: 150px;
//      background: linear-gradient(135deg, #FFB900, #FFDD4A);
//      bottom: 70px;
//      right: 60px;
//      animation: float 7s ease-in-out infinite reverse;
//    }
    
//    .abstract-shape:nth-child(3) {
//      width: 100px;
//      height: 100px;
//      background: linear-gradient(135deg, #34C759, #00E676);
//      bottom: 50px;
//      left: 80px;
//      animation: float 6s ease-in-out infinite;
//    }
    
//    @keyframes float {
//      0% {
//        transform: translateY(0px);
//      }
//      50% {
//        transform: translateY(-20px);
//      }
//      100% {
//        transform: translateY(0px);
//      }
//    }
    
//    @media (max-width: 992px) {
//      .hero-section {
//        flex-direction: column;
//        text-align: center;
//        padding: 64px 16px;
//      }
      
//      .hero-content {
//        margin-bottom: 48px;
//      }
      
//      .hero-buttons {
//        justify-content: center;
//      }
      
//      .hero-title {
//        font-size: 36px;
//      }
//    }
//  `]
//})
//export class HeroSectionComponent {}
