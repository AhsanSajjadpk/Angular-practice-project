import { Component, inject } from '@angular/core';
import { FormsModule, NgForm, NgModel } from '@angular/forms';
import { Category, CompanyDetail, CompanyForm, ContactDetails, ServiceDetail, ServiceModel, Type } from '../../models/company.model';
import { CommonModule} from '@angular/common';
import { Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environment/environment';

@Component({
  selector: 'app-company-detail-form',
  standalone: true,
  imports: [FormsModule,CommonModule],
  templateUrl: './company-detail-form.html',
  styleUrl: './company-detail-form.css',
})
export class MainPage {
 
  formModel: any = {}
  
      ngOnInit(): void {

   
    // Load the form with one default contact
    this.ContactDetailObj.push(new ContactDetails());
    this.ServiceDetailObj.push(new ServiceDetail());
  


    this.loadTypes();
    this.loadCategories();
    this.loadServices();
    this.getEmployeeData();
    
  }

  constructor(private router: Router){}
  
  // Http Client
  http = inject(HttpClient)
  baseURL = environment.baseApiUrl;
  

  // Objects
  companyObj: CompanyForm = new CompanyForm();

  CategoryObj: Category[] = []; 
  TypeObj: Type[] = []; 
  ServiceObj: ServiceModel[] = []; 


  // companyDetailObj: CompanyDetail = new CompanyDetail(); 
  companyDetailObj: CompanyDetail []= []; 
  ContactDetailObj: ContactDetails[] = []; 
  ServiceDetailObj: ServiceDetail[] = []; 



  addOtherContact() {
   this.ContactDetailObj.push(new ContactDetails());
}


//  this.formModel['ContactDetails'].push(new ContactDetails())

  addService() {
   this.ServiceDetailObj.push(new ServiceDetail());
  }


  // Functions

  onSave(form: NgForm) {
    if (form.valid) {
      // console.log('Form Submitted:', form.value);
      form.resetForm();
    }
  }

  onUndo(form: NgForm) {
    form.resetForm();
  }

  // onAddDetail(){
  //     this.router.navigate(['/child-details'])
  // }


  loadCategories() {
    this.http
      .get(`${this.baseURL}api/CompanyCategory/getAllCompanyCategory`)
      .subscribe((result: any) => {
        
        this.CategoryObj = result.data.value;
        // console.log("Categories: ", this.CategoryObj);
      });
  }
  
  loadTypes() {
    this.http
      .get(`${this.baseURL}api/CompanyTypes/getAllCompanyTypes`)
      .subscribe((result: any) => {
        
        this.TypeObj = result.data.value;
        // console.log("Company Types: ", this.TypeObj);
      });
  }

  loadServices() {
    this.http
      .get(`${this.baseURL}api/Service/getAllService`)
      .subscribe((result: any) => {
        
        this.ServiceObj = result.data;
        // console.log("Services Types: ", this.ServiceObj);
      });
  }

   getEmployeeData() {
    this.http
      .get(`${this.baseURL}api/CompanyDetail/getAllCompanyDetail`)
      .subscribe((result: any) => {
        this.companyDetailObj = result.data;
        // console.log("Company Detail: ", this.companyDetailObj);
      });
  }


 onSaveDetails() {
  const payload = {
    detailId: 0,
   parent_id: +this.formModel['ParentCompany'],
  code: this.formModel['companyCode'],
  companyName: this.formModel['companyName'],
  categoryId: +this.formModel['companyCategory'],
  contact: this.formModel['companyContact'],
  address : this.formModel['companyAddress'],
  typesId: +this.formModel['companyType'],
   group: false,
  active: this.formModel['companyStatus'],
  //formmodel[contactdetails].map   obj['contactname']

  contactDetailsModel : this.ContactDetailObj.map(obj => ({
    detailId: 0,
      // name: this.formModel['contactName'],
      // designation: this.formModel['contactDesignation'],
      // contactNo: this.formModel['contactNo']

      name: obj.name,
      designation: obj.designation,
      contactNo: obj.contactNo

    })),

  serviceDetailModel:this.ServiceDetailObj.map(obj => ({
    detailId: 0,
      // serviceId: +this.formModel['ServiceName'] 
      serviceId: obj.serviceId 
    }))

 
  };

    if (
    !payload.code || !payload.companyName || !payload.categoryId ||
    !payload.contact || !payload.address || !payload.typesId ||
    payload.contactDetailsModel.some(c => !c.name || !c.designation || !c.contactNo) ||
    payload.serviceDetailModel.some(s => !s.serviceId)
  ) {
    alert('All fields are required, including all contact and service details.');
    return; // stop execution
  }

  // console.log('Payload to be sent:', payload);

  this.http.post('http://192.168.0.216:8086/api/CompanyDetail/CreateCompanyWithDetails', payload)
    .subscribe({
      next: (res) => console.log('Success:', res),
      error: (err) => console.error('Error:', err)
    });
    alert("Record Added")
    this.router.navigate(['/company-list'])

}
}
