import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminDashboardWrapperComponent } from './admin-dashboard-wrapper.component';

describe('AdminDashboardWrapperComponent', () => {
  let component: AdminDashboardWrapperComponent;
  let fixture: ComponentFixture<AdminDashboardWrapperComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminDashboardWrapperComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminDashboardWrapperComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
