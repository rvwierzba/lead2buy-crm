import './assets/main.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import Toast from 'vue-toastification'
import 'vue-toastification/dist/index.css'

// Font Awesome via npm
import '@fortawesome/fontawesome-free/css/all.min.css'
import { library } from '@fortawesome/fontawesome-svg-core'
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome'
import { faUser, faBell, faChartLine } from '@fortawesome/free-solid-svg-icons'

import App from './App.vue'
import router from './router'

// Cria a instância do Vue
const app = createApp(App)

// Configura Font Awesome
library.add(faUser, faBell, faChartLine)
app.component('font-awesome-icon', FontAwesomeIcon)

// Usa os plugins
app.use(createPinia())
app.use(router)
app.use(Toast)

// Monta a aplicação
app.mount('#app')
