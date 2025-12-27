<template>
  <div class="card">
    <h3>Alertas Automáticos</h3>

    <ul class="alerts-list">
      <li v-for="(alert, i) in alerts" :key="i" :class="alert.type">
        {{ alert.message }}
      </li>
    </ul>

    <p v-if="alerts.length === 0" class="empty">
      Nenhum alerta encontrado. Tudo está estável.
    </p>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useReportStore } from '@/stores/reportStore'

const store = useReportStore()

// Helpers
function variation(curr, prev) {
  if (!prev || prev === 0) return 0
  return Number((((curr - prev) / prev) * 100).toFixed(1))
}

const alerts = computed(() => {
  const list = []

  const curr = store.funnelCompare?.current
  const prev = store.funnelCompare?.previous

  if (!curr || !prev) return list

  // ============================
  // 1. ALERTAS GLOBAIS DO FUNIL
  // ============================

  function variation(curr, prev) {
    if (!prev || prev === 0) return 0
    return Number((((curr - prev) / prev) * 100).toFixed(1))
  }

  const convVar = variation(curr.converted, prev.converted)
  if (convVar < -10) {
    list.push({
      type: 'danger',
      message: `Conversão global caiu ${Math.abs(convVar)}% em relação ao período anterior`
    })
  }

  const revVar = variation(curr.revenue, prev.revenue)
  if (revVar < -10) {
    list.push({
      type: 'danger',
      message: `Receita caiu ${Math.abs(revVar)}% no período`
    })
  }

  // ============================
  // 2. ALERTAS POR FONTE
  // ============================

  store.performanceBySource?.forEach(src => {
    if (src.conversionRate < 5) {
      list.push({
        type: 'warning',
        message: `Fonte "${src.source}" está com conversão muito baixa (${src.conversionRate.toFixed(1)}%)`
      })
    }
  })

  // ============================
  // 3. ALERTAS POR USUÁRIO
  // ============================

  const users = store.performanceByUser || []
  if (users.length > 0) {
    const avgConv =
      users.reduce((acc, u) => acc + u.conversionRate, 0) / users.length

    users.forEach(u => {
      // Conversão muito baixa
      if (u.conversionRate < avgConv * 0.6) {
        list.push({
          type: 'danger',
          message: `Usuário "${u.user}" está com conversão muito abaixo da média (${u.conversionRate.toFixed(
            1
          )}% vs média ${avgConv.toFixed(1)}%)`
        })
      }

      // Sem vendas
      if (u.converted === 0) {
        list.push({
          type: 'warning',
          message: `Usuário "${u.user}" não realizou nenhuma venda no período`
        })
      }

      // Ticket médio baixo
      if (u.converted > 0) {
        const ticket = u.revenue / u.converted
        if (ticket < curr.ticket * 0.5) {
          list.push({
            type: 'info',
            message: `Usuário "${u.user}" está com ticket médio muito abaixo do esperado`
          })
        }
      }
    })
  }

  // ============================
  // 4. INSIGHTS DO BACKEND
  // ============================

  store.insights?.gargalos?.forEach(g =>
    list.push({ type: 'danger', message: g })
  )

  store.insights?.anomalies?.forEach(a =>
    list.push({ type: 'warning', message: a })
  )

  store.insights?.recommendations?.forEach(r =>
    list.push({ type: 'info', message: r })
  )

  return list
})

</script>

<style scoped>
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 8px;
  padding: 1rem;
}

.alerts-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.alerts-list li {
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--ui-border);
  font-size: 0.95rem;
}

.alerts-list li:last-child {
  border-bottom: none;
}

.danger {
  color: var(--danger);
  font-weight: 600;
}

.warning {
  color: #d4a100;
  font-weight: 600;
}

.info {
  color: var(--primary-color);
}

.empty {
  color: var(--text-color-muted);
  font-style: italic;
  margin-top: 0.5rem;
}
</style>
