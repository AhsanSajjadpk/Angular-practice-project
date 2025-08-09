import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyLists } from './company-lists';

describe('CompanyLists', () => {
  let component: CompanyLists;
  let fixture: ComponentFixture<CompanyLists>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CompanyLists]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CompanyLists);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
