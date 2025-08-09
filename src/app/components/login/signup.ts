import { Component, inject } from '@angular/core';
import { FormsModule, NgForm, NgModel } from '@angular/forms';
import { Router } from '@angular/router';
import { User } from '../../models/company.model';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environment/environment';
import { RouterModule } from '@angular/router';


@Component({
  selector: 'app-signup',
  imports: [ FormsModule, CommonModule, RouterModule],
  templateUrl: './signup.html',
  styleUrl: './signup.css',
})
export class SignUp {

    loginModelObj: User = new User();
    http = inject(HttpClient);
    baseURL = environment.baseApiUrl


 
  errorMessage: string = '';

  constructor(private router: Router) {}

  onSubmit() {
    this.errorMessage = '';

      this.http.post(`${this.baseURL}api/Login/createLogin`, this.loginModelObj).subscribe(result =>{
        alert("user created")
        this.router.navigate(['/login']);
      })
  
  }
}
