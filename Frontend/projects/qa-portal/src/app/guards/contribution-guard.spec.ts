import { TestBed } from '@angular/core/testing';
import { CanActivateFn } from '@angular/router';

import { contributionGuard } from './contribution-guard';

describe('contributionGuard', () => {
  const executeGuard: CanActivateFn = (...guardParameters) => 
      TestBed.runInInjectionContext(() => contributionGuard(...guardParameters));

  beforeEach(() => {
    TestBed.configureTestingModule({});
  });

  it('should be created', () => {
    expect(executeGuard).toBeTruthy();
  });
});
