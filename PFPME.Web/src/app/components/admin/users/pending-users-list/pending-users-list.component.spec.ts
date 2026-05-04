import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PendingUsersListComponent } from './pending-users-list.component';

describe('PendingUsersListComponent', () => {
  let component: PendingUsersListComponent;
  let fixture: ComponentFixture<PendingUsersListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PendingUsersListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PendingUsersListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
