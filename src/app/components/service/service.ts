import { HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { environment } from '../../environment/environment';
import { ServiceModel } from '../../models/company.model';

@Component({
  selector: 'app-service',
  imports: [FormsModule],
  templateUrl: './service.html',
  styleUrl: './service.css'
})
export class Service {
  http = inject(HttpClient);
  baseURL = environment.baseApiUrl;

  // Use plain object
  ServiceObj: ServiceModel = {
    serviceId: 0,
    Code: '',
    serviceName: ''
  };

  onSave(form: NgForm) {
    if (form.valid) {
      console.log('Submitted:', form.value);
      form.resetForm();
    }
  }

  onUndo(form: NgForm) {
    form.resetForm();
  }

  onSaveService() {
    this.http
      .post<ServiceModel>(`${this.baseURL}api/Service/createService`, this.ServiceObj)
      .subscribe({
        next: (result: any) => {
          this.ServiceObj = result;
          alert("Service Added")
        },
       error: (err) => {
  console.error('Validation error:', err.error.errors);
}

      });
  }
}
