import { defineStore } from 'pinia'
import { ref, computed, onMounted } from 'vue'

export const useThemeStore = defineStore('theme', () => {
    const saved = localStorage.getItem('theme') || 'system'
    const theme = ref(saved) // 'light' | 'dark' | 'system'

    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)')

    const isDark = computed(() => {
        if (theme.value === 'dark') return true
        if (theme.value === 'light') return false
        return mediaQuery.matches // modo system
    })

    function applyTheme() {
        const html = document.documentElement
        if (isDark.value) html.classList.add('dark')
        else html.classList.remove('dark')
    }

    function setTheme(value) {
        theme.value = value
        localStorage.setItem('theme', value)
        applyTheme()
    }

    // ✅ Reage automaticamente quando o usuário muda o tema do sistema
    mediaQuery.addEventListener('change', () => {
        if (theme.value === 'system') {
            applyTheme()
        }
    })

    // inicializa ao carregar
    applyTheme()

    return { theme, isDark, setTheme, applyTheme }
})
