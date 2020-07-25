import 'bootstrap'
import 'bootstrap/dist/css/bootstrap.min.css'
import './assets/main.css'

import Vue from 'vue'
import App from './App.vue'
import BrandsList from './components/BrandsList'
import BrandEdit from './components/BrandEdit'
import BrandCreate from './components/BrandCreate'

import axios from 'axios'
import VueAxios from 'vue-axios'

Vue.use(VueAxios, axios)

import vuetify from './plugins/vuetify'
import VueRouter from 'vue-router'
Vue.use(VueRouter)

const routes = [
  { path: '/', component: BrandsList, name: "brandsList" },
  { path: '/brands/:id', component: BrandEdit, name: "brandEdit"  },
  { path: '/brands/create', component: BrandCreate, name: "brandCreate" }
]

const router = new VueRouter({
  mode: 'history',
  routes: routes
})

import moment from 'vue-moment'
Vue.use(moment);

import api from "./api"
Vue.use(api);

Vue.config.productionTip = false

new Vue({
  el: "#app",
  router: router,
  vuetify: vuetify,
  moment: moment,
  render: h => h(App)
})
