import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import apiService from '@/services/apiService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null)
  const user = ref(null)
  const loading = ref(false)

  // ============================
  // AUTENTICAÇÃO
  // ============================
  const isAuthenticated = computed(() => {
    // Evita considerar "null", "undefined" ou strings inválidas como token válido
    return typeof token.value === 'string' && token.value.trim().length > 10
  })

  // ============================
  // ROLE NORMALIZADA
  // ============================
  const role = computed(() => {
    const r = user.value?.role

    if (!r || typeof r !== 'string') return null

    // Normaliza: admin → Admin, ADMIN → Admin, etc.
    return r.charAt(0).toUpperCase() + r.slice(1).toLowerCase()
  })

  const isAdmin = computed(() => role.value === 'Admin')
  const isUser = computed(() => role.value === 'User')

  // Hierarquia de permissões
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
  // CHECK AUTH (VALIDAÇÃO DO TOKEN)
  // ============================
  async function checkAuth() {
    const storedToken = localStorage.getItem('token')
    const storedUser = localStorage.getItem('user')

    if (!storedToken || !storedUser) {
      clearSession()
      return
    }

    try {
      // Valida token chamando /auth/me
      const { data } = await apiService.me()

      token.value = storedToken
      user.value = data

      localStorage.setItem('user', JSON.stringify(data))
    } catch {
      // Token expirado ou inválido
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
    checkAuth
  }
})
