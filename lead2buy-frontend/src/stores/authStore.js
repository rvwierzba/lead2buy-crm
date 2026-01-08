import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import apiService from '@/services/apiService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null)
  const user = ref(null)
  const loading = ref(false)

  // ============================
  // MÉTODO FALTANTE — ESSENCIAL
  // ============================
  function getToken() {
    return token.value
  }

  // ============================
  // AUTENTICAÇÃO
  // ============================
  const isAuthenticated = computed(() => {
    return typeof token.value === 'string' && token.value.trim().length > 10
  })

  // ============================
  // ROLE NORMALIZADA
  // ============================
  const role = computed(() => {
    const r = user.value?.role
    if (!r || typeof r !== 'string') return null
    return r.charAt(0).toUpperCase() + r.slice(1).toLowerCase()
  })

  const isAdmin = computed(() => role.value === 'Admin')
  const isUser = computed(() => role.value === 'User')

  const hierarchy = ['User', 'Admin']

  function can(requiredRole) {
    if (!role.value) return false
    return hierarchy.indexOf(role.value) >= hierarchy.indexOf(requiredRole)
  }

  // ============================
  // SESSÃO
  // ============================
  function setSession(jwt, userData) {
    token.value = jwt
    user.value = userData

    localStorage.setItem('token', jwt)
    localStorage.setItem('user', JSON.stringify(userData))
  }

  function clearSession() {
    token.value = null
    user.value = null

    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }

  // ============================
  // LOGIN
  // ============================
  async function login(credentials) {
    loading.value = true
    try {
      const { data } = await apiService.login(credentials)
      setSession(data.token, data.user)
    } finally {
      loading.value = false
    }
  }

  // ============================
  // LOGOUT
  // ============================
  function logout() {
    clearSession()
  }

  // ============================
  // CHECK AUTH
  // ============================
  async function checkAuth() {
    const storedToken = localStorage.getItem('token')
    const storedUser = localStorage.getItem('user')

    if (!storedToken || !storedUser) {
      clearSession()
      return
    }

    try {
      const { data } = await apiService.me()

      token.value = storedToken
      user.value = data

      localStorage.setItem('user', JSON.stringify(data))
    } catch {
      clearSession()
    }
  }

  return {
    token,
    user,
    role,
    loading,

    isAuthenticated,
    isAdmin,
    isUser,

    can,

    login,
    logout,
    checkAuth,

    getToken, // <-- AGORA EXISTE
  }
})
