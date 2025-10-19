import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CurrUserAnswer } from './curr-user-answer';

describe('CurrUserAnswer', () => {
  let component: CurrUserAnswer;
  let fixture: ComponentFixture<CurrUserAnswer>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CurrUserAnswer]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CurrUserAnswer);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
