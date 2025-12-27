<template>
  <div class="card">
    <h3>Insights Inteligentes</h3>

    <div v-if="loading">Carregando...</div>

    <div v-else>
      <section v-if="i.gargalos?.length">
        <h4>🔴 Gargalos Detectados</h4>
        <ul>
          <li v-for="(g, idx) in i.gargalos" :key="idx">{{ g }}</li>
        </ul>
      </section>

      <section v-if="i.strengths?.length">
        <h4>🟢 Pontos Fortes</h4>
        <ul>
          <li v-for="(s, idx) in i.strengths" :key="idx">{{ s }}</li>
        </ul>
      </section>

      <section v-if="i.anomalies?.length">
        <h4>🟠 Anomalias</h4>
        <ul>
          <li v-for="(a, idx) in i.anomalies" :key="idx">{{ a }}</li>
        </ul>
      </section>

      <section v-if="i.recommendations?.length">
        <h4>🔴 Recomendações Prioritárias</h4>
        <ul>
          <li v-for="(r, idx) in i.recommendations" :key="idx">{{ r }}</li>
        </ul>
      </section>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

const loading = computed(() => store.loading)
const i = computed(() => store.insights || {})
</script>

<style scoped>
.card {
  padding: 1rem;
  border: 1px solid var(--ui-border);
  border-radius: 8px;
}

h4 {
  margin-top: 1rem;
}
</style>
