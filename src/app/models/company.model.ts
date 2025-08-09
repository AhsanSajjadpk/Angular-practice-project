// Table Classes

export class User {
  userid: string;
  password: string;

  constructor() {
    this.userid = '';
    this.password = '';
  }
}

export class ServiceModel {
  serviceId: number;
  Code: string;
  serviceName: string;

  constructor() {
    this.serviceId = 0;
    this.Code = '';
    this.serviceName = '';
  }
}

export class Type {
  typeId: number;
  code: string;
  types: string;

  constructor() {
    this.typeId = 0;
    this.code = '';
    this.types = '';
  }
}

export class Category {
  categoryId: number;
  code: string;
  category: string;

  constructor() {
    this.categoryId = 0;
    this.code = '';
    this.category = '';
  }
}

export class ContactDetails {
  detail_id: number;
  name: string;
  designation: string;
  contactNo: string;

  constructor() {
    this.detail_id = 0;
    this.name = '';
    this.designation = '';
    this.contactNo = '';
  }
}

export class CompanyDetail {
  parent_id: number;
  detailId: number;
  code: string;
  companyName: string;
  categoryId: number;
  typesId: number;
  contact: string;
  group: number;
  active: number;
  address: string;

  constructor() {
    this.parent_id = 0;
    this.detailId = 0;
    this.code = '';
    this.companyName = '';
    this.categoryId = 0;
    this.typesId = 0;
    this.contact = '';
    this.group = 0;
    this.active = 0;
    this.address = '';
  }
}

export class ServiceDetail {
  detailId: number;
  serviceId: number;

  constructor() {
    this.detailId = 0;
    this.serviceId = 0;
  }
}

// Combined Table Class

export class CompanyForm {
  parent_id: number;
  detailId: number;
  code: string;
  companyName: string;
  categoryId: string;
  contact: string;
  typesId: string;
  groupCheck: boolean;
  active: boolean;
  address: string;
  contactDetailsModel : ContactDetails[];
  serviceDetailModel:ServiceDetail[];

  constructor() {
    this.parent_id = 0;
    this.detailId = 0;
    this.code = '000F';
    this.companyName = '';
    this.categoryId = '';
    this.contact = '';
    this.typesId = '';
    this.groupCheck = false;
    this.active = false;
    this.address = '';
    this.contactDetailsModel = [];
    this.serviceDetailModel=[];
  }
}
