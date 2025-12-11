import './assets/main.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import Toast from 'vue-toastification'
import 'vue-toastification/dist/index.css'


import App from './App.vue'
import router from './router'

// Cria a instância do Vue
const app = createApp(App)


// Usa os plugins
app.use(createPinia())
app.use(router)
app.use(Toast)

// Monta a aplicação
app.mount('#app')
