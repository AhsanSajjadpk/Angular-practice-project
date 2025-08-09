import { Component, inject } from '@angular/core';
import { FormsModule, NgForm, NgModel } from '@angular/forms';
import { Router } from '@angular/router';
import { User } from '../../models/company.model';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environment/environment';
import { RouterModule } from '@angular/router';


@Component({
  selector: 'app-login',
  imports: [FormsModule, CommonModule, RouterModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  loginModelObj: User = new User();
  userList: User[] = [];
  http = inject(HttpClient);
  baseURL = environment.baseApiUrl;

  errorMessage: string = '';

  ngOnInit(): void {
    this.getAllUser();
  }

  constructor(private router: Router) {}

onSubmit() {
  this.errorMessage = '';

  const matchedUser = this.userList.find(
    (user: any) =>
      user.userId === this.loginModelObj.userid &&
      user.password === this.loginModelObj.password
  );

  if (matchedUser) {
    localStorage.setItem('isLoggedIn', 'true');

    this.router.navigate(['/home']);
  } else {
    this.errorMessage = 'Wrong user ID or password';
  }
}



  getAllUser() {
    this.http
      .get(`${this.baseURL}api/Login/getAllLogin`)
      .subscribe((result: any) => {
        this.userList = result.data;
      });
  }
}
