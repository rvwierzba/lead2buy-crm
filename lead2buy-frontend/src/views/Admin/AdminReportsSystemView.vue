<template>
  <div>
    <h3>Relatório do Sistema</h3>

    <div class="card">
      <p><strong>Versão do sistema:</strong> 1.0.0</p>
      <p><strong>API:</strong> {{ apiUrl }}</p>
      <p><strong>Ambiente:</strong> Produção</p>
      <p><strong>Uptime:</strong> {{ uptime }}</p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'

const apiUrl = import.meta.env.VITE_API_URL
const uptime = ref('Carregando...')

onMounted(() => {
  uptime.value = new Date().toLocaleString('pt-BR')
})
</script>

<style scoped>
.card p {
  margin: 0.3rem 0;
}
</style>
