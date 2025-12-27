import './assets/css/main.css'


import { createApp } from 'vue'
import { createPinia } from 'pinia'
import Toast from 'vue-toastification'
import 'vue-toastification/dist/index.css'

import App from './App.vue'
import router from './router'

import { useAuthStore } from '@/stores/authStore'
import { useThemeStore } from '@/stores/themeStore'

import signalRService from '@/services/signalRService'

// ✅ Diretiva de permissões
import canDirective from '@/directives/can.js'

async function bootstrap() {
    const app = createApp(App)

    // ✅ Inicializa Pinia antes de tudo
    const pinia = createPinia()
    app.use(pinia)

    // ✅ Carrega sessão ANTES de iniciar o router
    const authStore = useAuthStore()
    try {
        await authStore.checkAuth()
    } catch (err) {
        console.error('Erro ao carregar sessão:', err)
    }

    // ✅ Aplica tema salvo (Dark/Light/System)
    const themeStore = useThemeStore()
    themeStore.applyTheme()

    // ✅ Inicia SignalR se estiver autenticado
    if (authStore.isAuthenticated) {
        signalRService.start()
    }

    // ✅ Plugins globais
    app.use(router)
    app.use(Toast)

    // ✅ Diretiva global de permissões
    app.directive('can', canDirective)

    // ✅ Monta aplicação
    app.mount('#app')
}

bootstrap()
