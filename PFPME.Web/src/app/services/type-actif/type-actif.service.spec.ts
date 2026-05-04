import { TestBed } from '@angular/core/testing';

import { TypeActifService } from './type-actif.service';

describe('TypeActifService', () => {
  let service: TypeActifService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TypeActifService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
