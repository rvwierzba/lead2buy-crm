import './assets/main.css'

import { createApp } from 'vue'
import { createPinia } from 'pinia'
import Toast from 'vue-toastification'
import 'vue-toastification/dist/index.css'

import App from './App.vue'
import router from './router'
import { useAuthStore } from './stores/authStore'

// Cria a instância do Vue
const app = createApp(App)

const pinia = createPinia()
app.use(pinia)

// ✅ Carrega sessão ANTES de iniciar o router
const authStore = useAuthStore()
authStore.checkAuth()

// Usa os plugins
app.use(router)
app.use(Toast)

// Monta a aplicação
app.mount('#app')
