import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { environment } from '../../environment/environment';
import { Category } from '../../models/company.model';

@Component({
  selector: 'app-company-category',
  imports: [FormsModule],
  templateUrl: './company-category.html',
  styleUrl: './company-category.css'
})
export class CompanyCategory {

  http = inject(HttpClient)
  baseURL = environment.baseApiUrl;
  CategoryObj: Category = new Category(); 

    onSave(form: NgForm) {
    if (form.valid) {
      console.log('Submitted:', form.value);
      // TODO: Save logic here (e.g., API call)
      form.resetForm();
    }
  }

  onUndo(form: NgForm) {
    form.resetForm();
  }


  onSaveCategory() {
    this.http
    .post<Category>(`${this.baseURL}api/CompanyCategory/createCompanyCategory`, this.CategoryObj)
    .subscribe((result : any ) => {
      this.CategoryObj = result;
      alert("Category Added")
      });
    }

}
