import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PendingPmeListComponent } from './pending-pme-list.component';

describe('PendingPmeListComponent', () => {
  let component: PendingPmeListComponent;
  let fixture: ComponentFixture<PendingPmeListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PendingPmeListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PendingPmeListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
