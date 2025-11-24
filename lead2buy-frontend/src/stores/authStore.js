import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import apiService from '../services/apiService';

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null);
  const user = ref(null);

  const isAuthenticated = computed(() => !!token.value);

  async function login(credentials) {
    try {
      const response = await apiService.login(credentials);
      const newToken = response.data.token;

      localStorage.setItem('token', newToken);
      token.value = newToken;

      // Se o backend retornar dados do usuário, podemos salvar aqui futuramente
      // user.value = response.data.user;

      return true;
    } catch {
      localStorage.removeItem('token');
      token.value = null;
      user.value = null;
      return false;
    }
  }

  function logout() {
    localStorage.removeItem('token');
    token.value = null;
    user.value = null;

    // Recarrega a página para limpar o estado e CSS
    window.location.href = '/login';
  }

  function checkAuth() {
    const savedToken = localStorage.getItem('token');
    token.value = savedToken || null;
  }

  return {
    token,
    user,
    isAuthenticated,
    login,
    logout,
    checkAuth
  };
});
