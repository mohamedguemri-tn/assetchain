import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PendingPmeDetailsComponent } from './pending-pme-details.component';

describe('PendingPmeDetailsComponent', () => {
  let component: PendingPmeDetailsComponent;
  let fixture: ComponentFixture<PendingPmeDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PendingPmeDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PendingPmeDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
