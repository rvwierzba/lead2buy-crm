import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import apiService from '../services/apiService';
import jwtDecode from 'jwt-decode';
import router from '../router';

export const useAuthStore = defineStore('auth', () => {
  // Estado inicial
  const token = ref(localStorage.getItem('token') || null);
  const user = ref(JSON.parse(localStorage.getItem('user')) || null);

  // ✅ Verifica se está autenticado e se o token não expirou
  const isAuthenticated = computed(() => {
    if (!token.value) return false;

    try {
      const decoded = jwtDecode(token.value);
      const now = Date.now() / 1000;

      return decoded.exp ? decoded.exp > now : true;
    } catch {
      return false;
    }
  });

  // ✅ Verifica se é admin
  const isAdmin = computed(() => {
    const role = user.value?.role?.toLowerCase();
    return role === 'admin' || role === 'administrator';
  });

  // ✅ LOGIN
  async function login(credentials) {
    try {
      const response = await apiService.login(credentials);

      const newToken = response.data.token;
      if (!newToken) throw new Error("Token não retornado pela API");

      // Salva token
      localStorage.setItem('token', newToken);
      token.value = newToken;

      // Decodifica claims
      const decoded = jwtDecode(newToken);
      const roleClaim =
        decoded.role ||
        decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
        null;

      // Monta usuário
      user.value = {
        id: decoded.sub,
        email: decoded.email,
        name: decoded.name || null,
        role: roleClaim
      };

      localStorage.setItem('user', JSON.stringify(user.value));

      return true;
    } catch (err) {
      console.error("Erro no login:", err);
      return false; // ✅ Não faz logout aqui
    }
  }

  // ✅ LOGOUT
  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');

    token.value = null;
    user.value = null;

    // ✅ Usa router, sem reload
    router.replace('/login');
  }

  // ✅ Recupera sessão (agora async)
  async function checkAuth() {
    const savedToken = localStorage.getItem('token');
    token.value = savedToken || null;

    if (!savedToken) {
      token.value = null;
      user.value = null;
      return;
    }

    try {
      const decoded = jwtDecode(savedToken);
      const now = Date.now() / 1000;

      // Token expirado
      if (decoded.exp && decoded.exp < now) {
        console.warn("Token expirado");
        logout();
        return;
      }

      const roleClaim =
        decoded.role ||
        decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
        null;

      user.value = {
        id: decoded.sub,
        email: decoded.email,
        name: decoded.name || null,
        role: roleClaim
      };

      localStorage.setItem('user', JSON.stringify(user.value));
    } catch {
      logout();
    }
  }

  // ✅ Getter simples
  function getToken() {
    return token.value;
  }

  return {
    token,
    user,
    isAuthenticated,
    isAdmin,
    login,
    logout,
    checkAuth,
    getToken
  };
});
