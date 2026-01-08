<template>
  <div class="insights-card">
    <h3>Insights Automáticos</h3>
    <p class="subtitle">Análise inteligente baseada nas metas e resultados</p>

    <!-- STATUS GERAL -->
    <div class="status-box" :class="statusClass">
      <strong>{{ statusLabel }}</strong>
      <span>{{ statusDescription }}</span>
    </div>

    <!-- DIAGNÓSTICO -->
    <div class="section">
      <h4>Diagnóstico do Desempenho</h4>
      <ul>
        <li v-for="item in diagnosis" :key="item" class="item">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- PONTOS FORTES -->
    <div class="section">
      <h4>Pontos Fortes</h4>
      <ul>
        <li v-for="item in strengths" :key="item" class="item good">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- ANOMALIAS -->
    <div class="section">
      <h4>Anomalias Detectadas</h4>
      <ul>
        <li v-for="item in anomalies" :key="item" class="item warn">
          {{ item }}
        </li>
      </ul>
    </div>

    <!-- RECOMENDAÇÕES -->
    <div class="section">
      <h4>Recomendações Prioritárias</h4>
      <ul>
        <li v-for="rec in recommendations" :key="rec.title" class="rec-item">
          <strong>{{ rec.title }}</strong>
          <p>{{ rec.description }}</p>
          <span class="priority">Prioridade: {{ rec.priority }}</span>
        </li>
      </ul>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  report: {
    type: Object,
    required: true,
  },
})

function percent(meta, real) {
  if (!meta || meta === 0) return 0
  return Number(((real / meta) * 100).toFixed(1))
}

const leads = percent(props.report.leads.meta, props.report.leads.real)
const opps = percent(props.report.opportunities.meta, props.report.opportunities.real)
const conv = percent(props.report.converted.meta, props.report.converted.real)
const rev = percent(props.report.revenue.meta, props.report.revenue.real)

const avg = computed(() => (leads + opps + conv + rev) / 4)

const statusLabel = computed(() => {
  if (avg.value >= 100) return 'Excelente'
  if (avg.value >= 70) return 'Bom'
  if (avg.value >= 40) return 'Atenção'
  return 'Crítico'
})

const statusDescription = computed(() => {
  if (avg.value >= 100) return 'As metas foram superadas com folga.'
  if (avg.value >= 70) return 'Bom desempenho, mas ainda há espaço para otimização.'
  if (avg.value >= 40) return 'Desempenho abaixo do ideal. Ajustes são recomendados.'
  return 'Desempenho crítico. Ações imediatas são necessárias.'
})

const statusClass = computed(() => {
  if (avg.value >= 100) return 'excellent'
  if (avg.value >= 70) return 'good'
  if (avg.value >= 40) return 'warn'
  return 'bad'
})

const diagnosis = computed(() => {
  const list = []

  if (leads < 70) list.push('Captação de leads abaixo da meta.')
  if (opps < 70) list.push('Baixa conversão de leads em oportunidades.')
  if (conv < 70) list.push('Conversão final abaixo do esperado.')
  if (rev < 70) list.push('Receita abaixo da meta estabelecida.')

  if (list.length === 0) list.push('Nenhum gargalo crítico detectado.')

  return list
})

const strengths = computed(() => {
  const list = []

  if (leads >= 100) list.push('Captação de leads excelente.')
  if (opps >= 100) list.push('Conversão para oportunidades acima da meta.')
  if (conv >= 100) list.push('Conversão final muito acima da meta.')
  if (rev >= 100) list.push('Receita superou a meta.')

  if (list.length === 0) list.push('Nenhum ponto forte significativo detectado.')

  return list
})

const anomalies = computed(() => {
  const list = []

  if (leads > 120 && opps < 50)
    list.push('Muitos leads, mas poucas oportunidades — possível problema de qualificação.')

  if (opps > 100 && conv < 40)
    list.push('Muitas oportunidades, mas poucas conversões — possível problema de fechamento.')

  if (rev < 30 && conv > 80)
    list.push('Boa conversão, mas receita muito baixa — ticket médio pode estar baixo.')

  if (list.length === 0) list.push('Nenhuma anomalia relevante detectada.')

  return list
})

const recommendations = computed(() => {
  const list = []

  if (leads < 70)
    list.push({
      title: 'Aumentar captação de leads',
      description: 'Invista em campanhas e canais que já demonstraram boa performance.',
      priority: 9,
    })

  if (opps < 70)
    list.push({
      title: 'Melhorar qualificação de leads',
      description: 'Treine a equipe para identificar oportunidades reais mais cedo.',
      priority: 8,
    })

  if (conv < 70)
    list.push({
      title: 'Otimizar processo de fechamento',
      description: 'Reveja objeções comuns e fortaleça o pitch de vendas.',
      priority: 7,
    })

  if (rev < 70)
    list.push({
      title: 'Aumentar ticket médio',
      description: 'Considere upsell, cross-sell e ofertas de maior valor agregado.',
      priority: 6,
    })

  if (list.length === 0)
    list.push({
      title: 'Desempenho excelente',
      description: 'Continue com a estratégia atual — os resultados estão acima da meta.',
      priority: 1,
    })

  return list
})
</script>

<style scoped>
.insights-card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.subtitle {
  font-size: 0.85rem;
  color: var(--text-color-muted);
}

.status-box {
  padding: 0.75rem;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  gap: 0.25rem;
}

.status-box.excellent {
  background: rgba(22, 163, 74, 0.12);
  color: #166534;
}
.status-box.good {
  background: rgba(34, 197, 94, 0.12);
  color: #15803d;
}
.status-box.warn {
  background: rgba(245, 158, 11, 0.12);
  color: #92400e;
}
.status-box.bad {
  background: rgba(220, 38, 38, 0.12);
  color: #991b1b;
}

.section h4 {
  margin-bottom: 0.25rem;
}

.item {
  margin-bottom: 0.25rem;
}

.item.good {
  color: #166534;
}

.item.warn {
  color: #92400e;
}

.rec-item {
  margin-bottom: 0.75rem;
}

.priority {
  font-size: 0.75rem;
  color: var(--text-color-muted);
}
</style>
