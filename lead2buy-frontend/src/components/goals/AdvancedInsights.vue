<template>
  <div class="insights-wrapper">

    <!-- SCORE -->
    <div class="score-box">
      <h3>Score Geral</h3>
      <div class="score">{{ insights.score }}</div>
      <p class="summary">{{ insights.summary }}</p>
    </div>

    <!-- GARGALOS -->
    <div class="section">
      <h4>Gargalos Detectados</h4>
      <ul>
        <li v-for="item in insights.weaknesses" :key="item" class="bad">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- PONTOS FORTES -->
    <div class="section">
      <h4>Pontos Fortes</h4>
      <ul>
        <li v-for="item in insights.strengths" :key="item" class="good">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- ANOMALIAS -->
    <div class="section">
      <h4>Anomalias</h4>
      <ul>
        <li v-for="item in insights.anomalies" :key="item" class="warn">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- RECOMENDAÇÕES -->
    <div class="section">
      <h4>Recomendações Prioritárias</h4>
      <ul class="recommendations">
        <li v-for="rec in insights.recommendations" :key="rec.title">
          <strong>{{ rec.title }}</strong>
          <p>{{ rec.description }}</p>
          <span class="priority">Prioridade: {{ rec.priority }}</span>
        </li>
      </ul>
    </div>

  </div>
</template>

<script setup>
const props = defineProps({
  insights: { type: Object, required: true }
})
</script>

<style scoped>
.insights-wrapper {
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}

.score-box {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  padding: 1rem;
  border-radius: 10px;
  text-align: center;
}

.score {
  font-size: 2.5rem;
  font-weight: bold;
  color: var(--primary-color);
}

.summary {
  margin-top: 0.5rem;
  font-size: 0.9rem;
  color: var(--text-color-muted);
}

.section h4 {
  margin-bottom: 0.5rem;
}

.section ul {
  padding-left: 1rem;
}

.good {
  color: #16a34a;
}
.bad {
  color: #dc2626;
}
.warn {
  color: #f59e0b;
}

.recommendations li {
  margin-bottom: 1rem;
}

.priority {
  font-size: 0.75rem;
  color: var(--text-color-muted);
}
</style>
