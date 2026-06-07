import { createApp } from 'vue'
import './style.css'
import App from './App.vue'
import router from './router'
import Vue3PersianDatetimePicker from 'vue3-persian-datetime-picker'

const app = createApp(App)
app.use(router)
app.component('DatePicker', Vue3PersianDatetimePicker)
app.mount('#app')
