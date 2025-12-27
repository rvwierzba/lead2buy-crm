<template>
  <DefaultLayout>
    <div class="notfound">
      <h1>404</h1>
      <p>Página não encontrada.</p>
      <RouterLink to="/" class="btn">Voltar ao início</RouterLink>
    </div>
  </DefaultLayout>
</template>

<script setup>
import DefaultLayout from '@/layouts/DefaultLayout.vue'
</script>

<style scoped>
.notfound {
  text-align: center;
  padding: 3rem 1rem;
}
h1 {
  font-size: 3rem;
  margin-bottom: 0.5rem;
}
.btn {
  display: inline-block;
  margin-top: 1rem;
  padding: 0.5rem 1rem;
  border-radius: 6px;
  background-color: var(--primary-color);
  color: #fff;
  text-decoration: none;
}
</style>
