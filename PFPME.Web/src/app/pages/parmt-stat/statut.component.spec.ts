import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ParmtStatComponent } from './parmt-stat.component';

describe('ParmtStatComponent', () => {
  let component: ParmtStatComponent;
  let fixture: ComponentFixture<ParmtStatComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ParmtStatComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ParmtStatComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
