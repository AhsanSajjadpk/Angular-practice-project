import { Component, inject } from '@angular/core';
import { FormsModule, NgForm, NgModel } from '@angular/forms';
import {
  Category,
  CompanyDetail,
  CompanyForm,
  ContactDetails,
  ServiceDetail,
  ServiceModel,
  Type,
} from '../../models/company.model';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environment/environment';

@Component({
  selector: 'app-view-company-detail-form',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './view-company-detail-form.html',
  styleUrl: './view-company-detail-form.css',
})
export class ViewDetailFormComponent {
  http = inject(HttpClient);
  baseURL = environment.baseApiUrl;

  // Objects
  companyObj: CompanyForm = new CompanyForm();
  companyDetailObj: CompanyDetail[] = [];
  contactDetailObj: ContactDetails[] = [];
  serviceDetailObj: ServiceDetail[] = [];

  CategoryObj: Category[] = [];
  TypeObj: Type[] = [];
  ServiceObj: ServiceModel[] = [];

  // Constructor
  constructor(private router: Router, private route: ActivatedRoute) {}

  ngOnInit() {


   

    //getting params
    this.route.queryParams.subscribe((params) => {
      const detailId = params['detailId'];

      this.contactDetailObj.push(new ContactDetails());
      this.serviceDetailObj.push(new ServiceDetail());
      
      //calling Apis
      this.loadTypes();
      this.loadCategories();
      this.loadServices();
      this.getCompanyData();
      this.onViewDetail(detailId);
    });


    //  this.contactDetailObj = this.companyObj.contactDetail || [];
    // alert(this.contactDetailObj);

    
  }

  //  companyObjs = [
  //     { name: '', designation: '', contactno: '' }
  //   ];

  //   addOther() {
  //     this.companyObjs.push({ name: '', designation: '', contactno: '' });
  //     console.log(this.companyObjs);
  //   }

  services = [{ selectedService: '' }];

  // List of service options for dropdown
  serviceOptions = [
    'Consulting',
    'Development',
    'Design',
    'Marketing',
    'Support',
  ];

  // Add new empty service row
  addService() {
    this.services.push({ selectedService: '' });
  }

  onSave(form: NgForm) {
    if (form.valid) {
      form.resetForm();
    }
  }

  onUndo(form: NgForm) {
    form.resetForm();
  }

  goTOList() {
    this.router.navigate(['/company-list']);
  }

  getCompanyData() {
    this.http
      .get(`${this.baseURL}api/CompanyDetail/getAllCompanyDetail`)
      .subscribe((result: any) => {
        this.companyDetailObj = result.data;
        console.log('Company Detail: ', this.companyDetailObj);
      });
  }

  onViewDetail(detailId: number) {
    this.http
      .get(`${this.baseURL}api/CompanyDetail/get-full-details/` + detailId)
      .subscribe((result: any) => {
        this.companyObj = result.data;
        console.log('Company Detail: ', this.companyObj);
        console.log('-------------------------------------------------- ');

         // ✅ Assign contact details AFTER companyObj is populated
      this.contactDetailObj = this.companyObj.contactDetailsModel || [];
      this.serviceDetailObj = this.companyObj.serviceDetailModel || [];

      console.log('Contact Detail:', this.contactDetailObj);
      });
  }

  loadCategories() {
    this.http
      .get(`${this.baseURL}api/CompanyCategory/getAllCompanyCategory`)
      .subscribe((result: any) => {
        this.CategoryObj = result.data.value;
        // console.log("Categories: ", this.CategoryObj);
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
        // console.log("Company Types: ", this.TypeObj);
      });
  }

  getTypeNameById(id: number): string {
    if (!this.TypeObj || !Array.isArray(this.TypeObj)) {
      return 'Unknown';
    }
    const type = this.TypeObj.find((typ) => typ.typeId === id);
    return type ? type.types : 'Unknown';
  }

  getServiceNameById(id: number): string {
    if (!this.ServiceObj || !Array.isArray(this.ServiceObj)) {
      return 'Unknown';
    }
    const type = this.ServiceObj.find((typ) => typ.serviceId === id);
    return type ? type.serviceName : 'Unknown';
  }

  
  loadServices() {
    this.http
      .get(`${this.baseURL}api/Service/getAllService`)
      .subscribe((result: any) => {
        this.ServiceObj = result.data;
        // console.log("Services Types: ", this.ServiceObj);
      });
  }

  getParentCompanyName(parentId: number): string {
    const parent = this.companyDetailObj?.find((c) => c.detailId === parentId);
    return parent ? parent.companyName : 'Unknown';
  }
}
