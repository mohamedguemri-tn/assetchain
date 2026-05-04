import { TestBed } from '@angular/core/testing';

import { ParmtStatService } from './parmt-stat.service';

describe('ParmtStatService', () => {
  let service: ParmtStatService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ParmtStatService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
