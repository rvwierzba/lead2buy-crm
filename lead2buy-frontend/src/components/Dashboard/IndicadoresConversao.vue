<template>
  <div class="indicadores-conversao">
    <h3>Indicadores de Conversão</h3>
    <ul>
      <li v-for="(valor, nome) in indicadores" :key="nome">
        <strong>{{ nome }}:</strong> {{ valor }}
      </li>
    </ul>
  </div>
</template>

<script setup>
defineProps({ indicadores: Object });
</script>

<style scoped>
.indicadores-conversao {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 12px;
  padding: 1rem;
  margin-top: 2rem;
}
ul {
  list-style: none;
  padding: 0;
}
li {
  margin-bottom: 0.5rem;
  color: var(--text-color);
}
</style>
