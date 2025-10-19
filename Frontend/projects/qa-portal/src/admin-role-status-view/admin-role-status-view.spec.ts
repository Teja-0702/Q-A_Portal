import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AdminRoleStatusView } from './admin-role-status-view';

describe('AdminRoleStatusView', () => {
  let component: AdminRoleStatusView;
  let fixture: ComponentFixture<AdminRoleStatusView>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminRoleStatusView]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminRoleStatusView);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
