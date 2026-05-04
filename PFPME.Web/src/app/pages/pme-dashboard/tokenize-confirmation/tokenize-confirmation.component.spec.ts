import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TokenizeConfirmationComponent } from './tokenize-confirmation.component';

describe('TokenizeConfirmationComponent', () => {
  let component: TokenizeConfirmationComponent;
  let fixture: ComponentFixture<TokenizeConfirmationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TokenizeConfirmationComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TokenizeConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
