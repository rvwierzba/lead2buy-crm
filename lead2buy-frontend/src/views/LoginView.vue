<template>
  <div class="login-container">
    <form @submit.prevent="handleLogin" class="login-form">
      <img src="@/assets/l2b_logo.png" alt="Lead2Buy Logo" class="logo" />

      <div class="form-group">
        <label for="email">Email</label>
        <input
          type="email"
          id="email"
          v-model="email"
          required
          placeholder="seuemail@exemplo.com"
        />
      </div>

      <div class="form-group">
        <label for="password">Senha</label>
        <input
          type="password"
          id="password"
          v-model="password"
          required
          placeholder="••••••••"
        />
      </div>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Entrando...' : 'Entrar' }}
      </button>

      <p class="register-link">
        Não tem uma conta?
        <router-link to="/register">Crie uma agora</router-link>
      </p>
    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { useToast } from 'vue-toastification';

const email = ref('');
const password = ref('');
const loading = ref(false);

const router = useRouter();
const toast = useToast();

const handleLogin = async () => {
  loading.value = true;

  try {
    const res = await fetch("/api/auth/login", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: email.value,
        password: password.value
      })
    });

    const data = await res.json();

    if (res.ok) {
      // Salva token no localStorage
      localStorage.setItem("token", data.token);

      toast.success("Login realizado com sucesso");
      router.push("/dashboard"); // redireciona para dashboard
    } else {
      // Mostra mensagem vinda da API
      toast.error(data.message || "Erro ao fazer login");

      // Opcional: log para dev
      if (data.developerHint) {
        console.warn("Developer hint:", data.developerHint);
      }
    }
  } catch (err) {
    toast.error("Erro inesperado. Tente novamente.");
    console.error("Login error:", err);
  }

  loading.value = false;
};
</script>

<style scoped>
.login-container {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background-color: var(--bg-color);
  padding: 20px 0;
  transition: background-color 0.3s ease;
}

.logo {
  max-width: 250px;
  margin-bottom: 30px;
}

.login-form {
  padding: 40px;
  background: var(--ui-bg);
  border-radius: 12px;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.08);
  width: 100%;
  max-width: 400px;
  display: flex;
  flex-direction: column;
  align-items: center;
  border: 1px solid var(--ui-border);
}

.form-group {
  margin-bottom: 20px;
  width: 100%;
  text-align: left;
}

label {
  display: block;
  margin-bottom: 8px;
  color: var(--text-color);
  font-weight: 600;
}

input {
  width: 100%;
  padding: 12px;
  border: 1px solid var(--ui-border);
  background-color: var(--bg-color);
  color: var(--text-color);
  border-radius: 8px;
  box-sizing: border-box;
}

button {
  width: 100%;
  padding: 14px;
  background-color: var(--primary-color);
  color: white;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  font-size: 16px;
  font-weight: bold;
  transition: background-color 0.3s ease;
}

button:hover {
  background-color: #3A378A;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.register-link {
  margin-top: 20px;
  font-size: 14px;
  color: var(--text-color);
}

.register-link a {
  color: var(--primary-color);
  font-weight: bold;
  text-decoration: none;
}
</style>
