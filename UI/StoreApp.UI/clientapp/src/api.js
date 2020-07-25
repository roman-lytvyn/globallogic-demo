import axios from "axios";

class BrandApi {
  constructor(http) {
    this.apiPath = "/brands";
    this.http = http;
  }

  async GetBrand(id) {
    return (await this.http.get(`${this.apiPath}/${id}`)).data;
  }
  async GetBrandsAsync(orderBy, pageIndex, pageSize) {
    return (await this.http.get(this.apiPath, {
      params: { orderBy, pageIndex, pageSize }
    })).data;
  }
  async CreateBrandAsync(brand) {
    await this.http.post(this.apiPath, brand);
  }
  async UpdateBrandAsync(id, brand) {
    await this.http.put(`${this.apiPath}/${id}`, brand);
  }
  async DeleteBrandAsync(id) {
    await this.http.delete(`${this.apiPath}/${id}`);
  }
}

class ApiClient {
  constructor(basePath) {
    this.basePath = basePath;

    this.http = axios.create({
      baseURL: basePath,
    });
  }

  get Brand() {
    return new BrandApi(this.http);
  }
}

/*  the Plugin */
export default {
  install: function (vue) {
    const instance = new ApiClient("/api/json");

    // /*  expose a global API method  */
    Object.defineProperty(vue, "$api", {
      get() {
        return instance;
      },
    });

    /*  expose a local API method  */
    Object.defineProperty(vue.prototype, "$api", {
      get() {
        return instance;
      },
    });
  },
};
