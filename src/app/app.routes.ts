import { Routes } from '@angular/router';
import { Home } from './components/home/home';
import { MainPage } from './components/company-detail-form/company-detail-form';
import { CompanyCategory } from './components/company-category/company-category';
import { CompanyType } from './components/company-type/company-type';
import { NotFound } from './components/not-found/not-found';
import { Service } from './components/service/service';
import { Login } from './components/login/login';
import { SignUp } from './components/login/signup';
import { AuthLayout } from '../app/layout/auth-layout/auth-layout';
import { MainLayout } from './layout/main-layout/main-layout';
import { CompanyLists } from './components/company-lists/company-lists';
import {ViewDetailFormComponent} from './components/company-detail-form/view-company-detail-form';
import { AuthGuard } from './auth-guard';


export const routes: Routes = [
  {
    path: '',
    component: AuthLayout,
    children: [
      { path: 'login', component: Login },
      { path: 'signup', component:  SignUp},
      { path: '', redirectTo: 'login', pathMatch: 'full' }
    ]
  },
  {
    path: '',
    component: MainLayout,
    canActivate: [AuthGuard],
    children: [
      { path: 'home', component: Home },
      { path: 'company-type', component: CompanyType },
      { path: 'company-category', component: CompanyCategory },
      { path: 'service', component: Service },
      { path: 'company-list', component: CompanyLists },
      { path: 'details', component: MainPage },
      { path: 'view-details', component: ViewDetailFormComponent },
      { path: '**', component: NotFound }
    ]
  }
];
