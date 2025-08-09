import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyType } from './company-type';

describe('CompanyType', () => {
  let component: CompanyType;
  let fixture: ComponentFixture<CompanyType>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompanyType]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CompanyType);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
