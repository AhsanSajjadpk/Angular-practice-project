import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { environment } from '../../environment/environment';
import { Type } from '../../models/company.model';

@Component({
  selector: 'app-company-type',
  imports: [ FormsModule],
  standalone: true,
  templateUrl: './company-type.html',
  styleUrl: './company-type.css'
})
export class CompanyType {

   http = inject(HttpClient)
  baseURL = environment.baseApiUrl;
  TypeObj: Type = new Type(); 



   onSave(form: NgForm) {
    if (form.valid) {
      console.log('Form Submitted:', form.value);
      // Save logic here
      form.resetForm();
    }
  }

  onUndo(form: NgForm) {
    form.resetForm();
  }


   onSaveType() {
     this.http
     .post<Type>(`${this.baseURL}api/CompanyTypes/createCompanyTypes`, this.TypeObj)
     .subscribe((result : any ) => {
       this.TypeObj = result;
       alert("Type Added")
        });
      }

}
