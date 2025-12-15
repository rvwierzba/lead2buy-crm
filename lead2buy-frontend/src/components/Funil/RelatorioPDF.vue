<template>
  <div ref="pdfContent" class="pdf-layout">
    <h1>Relatório de Desempenho</h1>

    <p><strong>Período:</strong> Últimos {{ period }} dias</p>
    <p><strong>Origem:</strong> {{ source || 'Todas' }}</p>
    <p><strong>Status:</strong> {{ status || 'Todos' }}</p>

    <!-- ✅ Estatísticas gerais -->
    <div class="stats">
      <div v-for="(value, key) in stats" :key="key" class="stat">
        <strong>{{ key }}:</strong> {{ value }}
      </div>
    </div>

    <!-- ✅ Funil de conversão -->
    <div class="funnel">
      <h2>Funil de Conversão</h2>
      <ul>
        <li v-for="step in funnelData" :key="step.stageName">
          {{ step.stageName }}: {{ step.count }}
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { ref, defineExpose } from 'vue';

defineProps({
  stats: Object,
  funnelData: Array,
  period: String,
  source: String,
  status: String
});

const pdfContent = ref(null);
defineExpose({ pdfContent });
</script>

<style scoped>
.pdf-layout {
  padding: 2rem;
  font-family: sans-serif;
  color: #333;
}

.stats {
  margin: 1rem 0;
}

.stat {
  margin-bottom: 0.5rem;
}

.funnel ul {
  list-style: none;
  padding: 0;
}
</style>
