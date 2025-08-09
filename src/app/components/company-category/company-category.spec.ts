import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyCategory } from './company-category';

describe('CompanyCategory', () => {
  let component: CompanyCategory;
  let fixture: ComponentFixture<CompanyCategory>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompanyCategory]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CompanyCategory);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
