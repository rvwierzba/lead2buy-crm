import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import apiService from '@/services/apiService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null)
  const user = ref(JSON.parse(localStorage.getItem('user') || 'null'))
  const loading = ref(false)

  // Autenticação básica
  const isAuthenticated = computed(() => !!token.value)

  // Roles diretas
  const role = computed(() => user.value?.role || null)
  const isAdmin = computed(() => role.value === 'admin')
  const isGestor = computed(() => role.value === 'gestor')
  const isVendedor = computed(() => role.value === 'vendedor')

  // Hierarquia de permissões
  const hierarchy = ['vendedor', 'gestor', 'admin']

  function can(requiredRole) {
    if (!role.value) return false

    const userIndex = hierarchy.indexOf(role.value)
    const requiredIndex = hierarchy.indexOf(requiredRole)

    return userIndex >= requiredIndex
  }

  function getToken() {
    return token.value
  }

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

  async function login(credentials) {
    loading.value = true
    try {
      const { data } = await apiService.login(credentials)
      setSession(data.token, data.user)
    } finally {
      loading.value = false
    }
  }

  function logout() {
    clearSession()
  }

  async function checkAuth() {
    const storedToken = localStorage.getItem('token')
    const storedUser = localStorage.getItem('user')

    if (storedToken && storedUser) {
      token.value = storedToken
      user.value = JSON.parse(storedUser)
    } else {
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
    isGestor,
    isVendedor,

    can,

    getToken,
    login,
    logout,
    checkAuth
  }
})
