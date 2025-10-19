import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminContributionStatusView } from './admin-contribution-status-view';

describe('AdminContributionStatusView', () => {
  let component: AdminContributionStatusView;
  let fixture: ComponentFixture<AdminContributionStatusView>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminContributionStatusView]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminContributionStatusView);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
