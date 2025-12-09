import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import apiService from '../services/apiService';
import jwtDecode from 'jwt-decode';

export const useAuthStore = defineStore('auth', () => {
  // Estado inicial a partir do localStorage
  const token = ref(localStorage.getItem('token') || null);
  const user = ref(JSON.parse(localStorage.getItem('user')) || null);

  // Verifica se está autenticado e se o token não expirou
  const isAuthenticated = computed(() => {
    if (!token.value) return false;
    try {
      const decoded = jwtDecode(token.value);
      const now = Date.now() / 1000; // segundos
      return decoded.exp ? decoded.exp > now : true;
    } catch {
      return false;
    }
  });

  // Verifica se é admin
  const isAdmin = computed(() => {
    const role = user.value?.role?.toLowerCase();
    return role === 'admin' || role === 'administrator';
  });

  // Login
  async function login(credentials) {
    try {
      const response = await apiService.login(credentials);

      // Token retornado pela API
      const newToken = response.data.token;
      if (!newToken) {
        throw new Error("Token não retornado pela API");
      }

      // Salva token no localStorage
      localStorage.setItem('token', newToken);
      token.value = newToken;

      // Decodifica JWT para extrair claims
      const decoded = jwtDecode(newToken);
      const roleClaim =
        decoded.role ||
        decoded["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] ||
        null;

      // Monta objeto de usuário
      user.value = {
        id: decoded.sub,
        email: decoded.email,
        role: roleClaim
      };

      // Persiste usuário
      localStorage.setItem('user', JSON.stringify(user.value));
      console.log("Login bem-sucedido:", user.value);

      return true;
    } catch (err) {
      console.error("Erro no login:", err);
      logout();
      return false;
    }
  }

  // Logout
  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    token.value = null;
    user.value = null;
    // Redireciona para login
    window.location.assign('/login');
  }

  // Recupera sessão
  function checkAuth() {
    const savedToken = localStorage.getItem('token');
    token.value = savedToken || null;

    if (savedToken) {
      try {
        const decoded = jwtDecode(savedToken);
        const now = Date.now() / 1000;

        // Se expirado → logout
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
          role: roleClaim
        };
        localStorage.setItem('user', JSON.stringify(user.value));
      } catch {
        logout();
      }
    } else {
      // Nenhum token salvo → limpa sessão
      token.value = null;
      user.value = null;
    }
  }

  // ✅ Getter simples para retornar o token como string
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
