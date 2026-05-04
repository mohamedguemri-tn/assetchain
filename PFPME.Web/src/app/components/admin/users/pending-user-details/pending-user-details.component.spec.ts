import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PendingUserDetailsComponent } from './pending-user-details.component';

describe('PendingUserDetailsComponent', () => {
  let component: PendingUserDetailsComponent;
  let fixture: ComponentFixture<PendingUserDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PendingUserDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PendingUserDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
