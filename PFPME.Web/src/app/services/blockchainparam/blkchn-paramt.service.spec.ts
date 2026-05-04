import { TestBed } from '@angular/core/testing';

import { SmeParmtBlkchnService } from './sme-parmt-blkchn.service';

describe('SmeParmtBlkchnService', () => {
  let service: SmeParmtBlkchnService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SmeParmtBlkchnService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
