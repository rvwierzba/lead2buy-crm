import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import apiService from '../services/apiService';
import jwtDecode from 'jwt-decode';

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('token') || null);
  const user = ref(JSON.parse(localStorage.getItem('user')) || null);

  const isAuthenticated = computed(() => !!token.value);
  const isAdmin = computed(() => {
    const role = user.value?.role?.toLowerCase();
    return role === 'admin' || role === 'administrator';
  });

  async function login(credentials) {
    try {
      const response = await apiService.login(credentials);
      const newToken = response.data.token;

      localStorage.setItem('token', newToken);
      token.value = newToken;

      // Decodifica o JWT para extrair role e outros dados
      const decoded = jwtDecode(newToken);
      user.value = {
        id: decoded.sub,
        email: decoded.email,
        role: decoded.role
      };

      localStorage.setItem('user', JSON.stringify(user.value));

      return true;
    } catch (err) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      token.value = null;
      user.value = null;
      return false;
    }
  }

  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    token.value = null;
    user.value = null;
    // usa o router em vez de forçar reload
    window.location.assign('/login');
  }

  function checkAuth() {
    const savedToken = localStorage.getItem('token');
    token.value = savedToken || null;

    if (savedToken) {
      try {
        const decoded = jwtDecode(savedToken);
        user.value = {
          id: decoded.sub,
          email: decoded.email,
          role: decoded.role
        };
        localStorage.setItem('user', JSON.stringify(user.value));
      } catch {
        // token inválido
        token.value = null;
        user.value = null;
        localStorage.removeItem('token');
        localStorage.removeItem('user');
      }
    }
  }

  return {
    token,
    user,
    isAuthenticated,
    isAdmin,
    login,
    logout,
    checkAuth
  };
});
