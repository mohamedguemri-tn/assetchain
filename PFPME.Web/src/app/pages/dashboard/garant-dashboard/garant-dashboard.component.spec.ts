import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GarantDashboardComponent } from './garant-dashboard.component';

describe('GarantDashboardComponent', () => {
  let component: GarantDashboardComponent;
  let fixture: ComponentFixture<GarantDashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GarantDashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GarantDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
