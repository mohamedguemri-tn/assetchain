import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SecteurActiviteComponent } from './secteur-activt.component';

describe('SecteurActivtComponent', () => {
  let component: SecteurActiviteComponent;
  let fixture: ComponentFixture<SecteurActiviteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SecteurActiviteComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SecteurActiviteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
