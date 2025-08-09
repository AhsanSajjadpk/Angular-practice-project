import { Component, inject } from '@angular/core';
import {
  Category,
  CompanyDetail,
  CompanyForm,
  Type,
} from '../../models/company.model';
import { CommonModule, NgClass } from '@angular/common';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environment/environment';

@Component({
  selector: 'app-company-lists',
  imports: [NgClass, CommonModule],
  templateUrl: './company-lists.html',
  styleUrl: './company-lists.css',
})
export class CompanyLists {
  http = inject(HttpClient);
  baseURL = environment.baseApiUrl;
  companyObj: CompanyForm = new CompanyForm();
  specificCompanyObj: CompanyForm = new CompanyForm();

  // companyDetailObj: CompanyDetail = new CompanyDetail();

  companyDetailObj: CompanyDetail[] = [];
  CategoryObj: Category[] = [];
  TypeObj: Type[] = [];

  expandedRows: { [key: number]: boolean } = {};

  constructor(private router: Router) {}

  ngOnInit(): void {
    this.getEmployeeData();
    this.loadTypes();
    this.loadCategories();
  }

  getEmployeeData() {
    this.http
      .get(`${this.baseURL}api/CompanyDetail/getAllCompanyDetail`)
      .subscribe((result: any) => {
        this.companyDetailObj = result.data;
        // console.log('Company Detail: ', this.companyDetailObj);
      });
  }

  loadCategories() {
    this.http
      .get(`${this.baseURL}api/CompanyCategory/getAllCompanyCategory`)
      .subscribe((result: any) => {
        this.CategoryObj = result.data.value;
        // console.log('Categories: ', this.CategoryObj);
      });
  }

  getCategoryNameById(id: number): string {
    if (!this.CategoryObj || !Array.isArray(this.CategoryObj)) {
      return 'Unknown';
    }

    const category = this.CategoryObj.find((cat) => cat.categoryId === id);
    return category ? category.category : 'Unknown';
  }

  loadTypes() {
    this.http
      .get(`${this.baseURL}api/CompanyTypes/getAllCompanyTypes`)
      .subscribe((result: any) => {
        this.TypeObj = result.data.value;
        // console.log('Company Types: ', this.TypeObj);
      });
  }

  getTypeNameById(id: number): string {
    if (!this.TypeObj || !Array.isArray(this.TypeObj)) {
      return 'Unknown';
    }
    const type = this.TypeObj.find((typ) => typ.typeId === id);
    // console.log('Type is : ', type);
    return type ? type.types : 'Unknown';
  }

  toggleRow(index: number) {
    this.expandedRows[index] = !this.expandedRows[index];
  }

  onViewDetails(detailId: number) {
    this.router.navigate(['/view-details'], {
      queryParams: { detailId: detailId },
    });
  }
  onEditDetails(detailId: number) {
    this.router.navigate(['/edit-details'], {
      queryParams: { detailId: detailId },
    });
  }

  onDeleteDetail(detailId: number) {


    for (let company of this.companyDetailObj) {
    if (company.parent_id === detailId) {
      alert("You can't Delete this record Directly, It has One or many Child Records.");
      return; 
    }
  }
  
    if (confirm('Are you sure you want to delete this?')) {
      this.http
        .delete<CompanyForm>(
          `${this.baseURL}api/CompanyDetail/DeleteCompanyAllDetail/`,
          { body: { detailId: detailId } }
        )
        .subscribe((result: CompanyForm) => {
          this.getEmployeeData();
        });
    } else {
      return;
    }
  }

  onCreateCompany() {
    this.router.navigate(['details']);
  }

}
