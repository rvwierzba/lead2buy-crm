<template>
  <DefaultLayout>
    <!-- HEADER -->
    <div class="page-header">
      <div>
        <h2>Insights IA</h2>
        <p class="subtitle">
          Análise inteligente do seu funil de vendas
        </p>
        <p class="last-update" v-if="lastUpdate">
          Última atualização: {{ lastUpdate }}
        </p>
      </div>

      <div class="actions">
        <select v-model="selectedUser" @change="reload" class="filter-input">
          <option value="">Todos os responsáveis</option>
          <option v-for="u in users" :key="u.id" :value="u.id">
            {{ u.name }}
          </option>
        </select>

        <input
          type="month"
          v-model="period"
          @change="reload"
          class="filter-input"
        />

        <button class="btn" @click="reload" :disabled="loading">
          Atualizar
        </button>
      </div>
    </div>

    <!-- TABS -->
    <div class="tabs">
      <button
        class="tab"
        :class="{ active: activeTab === 'overview' }"
        @click="activeTab = 'overview'"
      >
        Visão Geral & IA
      </button>
      <button
        class="tab"
        :class="{ active: activeTab === 'team' }"
        @click="activeTab = 'team'"
      >
        Eficiência da Equipe
      </button>
      <button
        class="tab"
        :class="{ active: activeTab === 'funnel' }"
        @click="activeTab = 'funnel'"
      >
        Funil de Vendas
      </button>
      <button
        class="tab"
        :class="{ active: activeTab === 'detailed' }"
        @click="activeTab = 'detailed'"
      >
        Análise Detalhada
      </button>
    </div>

    <!-- ALERTAS INTELIGENTES DE IA -->
    <div v-if="alerts.length" class="alerts">
      <div
        v-for="alert in alerts"
        :key="alert.title"
        class="alert"
        :class="'alert-' + (alert.type || 'info')"
      >
        <div class="alert-title">
          {{ alert.title }}
        </div>
        <div class="alert-description" v-if="alert.description">
          {{ alert.description }}
        </div>
      </div>
    </div>

    <!-- LOADING / ERRO GLOBAL -->
    <div v-if="loading" class="loading">
      <span class="spinner"></span> Carregando insights...
    </div>

    <div v-if="error" class="error">
      {{ error }}
    </div>

    <!-- CONTEÚDO DAS TABS -->
    <div v-if="!loading" class="content">
      <!-- ========================= -->
      <!-- TAB: VISÃO GERAL & IA     -->
      <!-- ========================= -->
      <section v-if="activeTab === 'overview'" class="tab-section">
        <!-- MÉTRICAS TOP (inspirado no print 2 e 3) -->
        <div class="metrics-grid">
          <div class="metric-card">
            <span class="label">Leads Totais</span>
            <strong class="value">{{ funnel.leads }}</strong>
          </div>
          <div class="metric-card">
            <span class="label">Convertidos</span>
            <strong class="value">{{ funnel.converted }}</strong>
          </div>
          <div class="metric-card">
            <span class="label">Conversão Global</span>
            <strong class="value">
              {{ globalEff }}%
            </strong>
          </div>
          <div class="metric-card">
            <span class="label">Receita Total</span>
            <strong class="value">
              R$ {{ format(funnel.revenue) }}
            </strong>
          </div>
        </div>

        <!-- BLOCO: ESTADO IA TEMPORARIAMENTE INDISPONÍVEL -->
        <div
          v-if="insightsError"
          class="ia-warning-card"
        >
          <h3>Análise IA temporariamente indisponível!</h3>
          <p>Erro técnico temporário. Tentaremos novamente em alguns minutos.</p>
          <div class="actions">
            <button class="btn secondary" @click="usePreviousInsights">
              Usar resultado anterior
            </button>
            <button class="btn" @click="reloadInsights">
              Tentar novamente
            </button>
          </div>
        </div>

        <!-- DIAGNÓSTICO DO FUNIL (como nos prints) -->
        <div class="grid-2">
          <div class="card">
            <h3>Diagnóstico do Funil</h3>

            <div class="sub-section">
              <h4>Gargalos Detectados</h4>
              <ul>
                <li
                  v-for="item in insights.weaknesses"
                  :key="'weak-' + item"
                  class="bad"
                >
                  {{ item }}
                </li>
                <li v-if="insights.weaknesses.length === 0" class="empty">
                  Nenhum gargalo crítico identificado.
                </li>
              </ul>
            </div>

            <div class="sub-section">
              <h4>Pontos Fortes</h4>
              <ul>
                <li
                  v-for="item in insights.strengths"
                  :key="'strength-' + item"
                  class="good"
                >
                  {{ item }}
                </li>
                <li v-if="insights.strengths.length === 0" class="empty">
                  Nenhum ponto forte destacado ainda.
                </li>
              </ul>
            </div>

            <div class="sub-section">
              <h4>Anomalias</h4>
              <ul>
                <li
                  v-for="item in insights.anomalies"
                  :key="'anom-' + item"
                  class="warn"
                >
                  {{ item }}
                </li>
                <li v-if="insights.anomalies.length === 0" class="empty">
                  Nenhuma anomalia relevante detectada.
                </li>
              </ul>
            </div>
          </div>

          <!-- RECOMENDAÇÕES PRIORITÁRIAS -->
          <div class="card">
            <h3>Recomendações Prioritárias</h3>
            <p class="subtitle">
              Ações ordenadas por impacto e prioridade
            </p>

            <ul class="recommendations">
              <li
                v-for="rec in insights.recommendations"
                :key="rec.title"
              >
                <div class="rec-header">
                  <strong>{{ rec.title }}</strong>
                  <span class="tag">
                    Prioridade: {{ rec.priority }}
                  </span>
                </div>
                <p>{{ rec.description }}</p>
                <p v-if="rec.estimatedImpact" class="impact">
                  Impacto estimado: {{ rec.estimatedImpact }}
                </p>
              </li>

              <li v-if="insights.recommendations.length === 0" class="empty">
                Nenhuma recomendação gerada ainda.
              </li>
            </ul>
          </div>
        </div>

        <!-- INSIGHTS GERAIS (como no print de e‑commerce) -->
        <div class="card full-width">
          <h3>Insights Gerais</h3>

          <div class="insights-general">
            <div class="item">
              <h4>Taxa de Conversão Baixa</h4>
              <p>
                Conversão atual: <strong>{{ globalEff }}%</strong>.
                Compare com a meta ou benchmark do seu mercado para entender o desvio.
              </p>
            </div>

            <div class="item">
              <h4>Organize melhor o funil</h4>
              <p>
                Use as recomendações de IA para identificar gargalos, priorizar ações e aumentar a eficiência entre etapas.
              </p>
            </div>
          </div>
        </div>
      </section>

      <!-- ========================= -->
      <!-- TAB: EFICIÊNCIA DA EQUIPE -->
      <!-- ========================= -->
      <section v-if="activeTab === 'team'" class="tab-section">
        <div class="card full-width">
          <h3>Eficiência da Equipe</h3>
          <p class="subtitle">
            Use o módulo de Ranking e Metas para analisar a performance individual e do time.
          </p>
          <p>
            Aqui você pode, por exemplo, integrar diretamente os dados do
            <strong>Ranking de Responsáveis</strong> e da
            <strong>Meta do Time</strong> para uma visão consolidada da equipe.
          </p>
        </div>
      </section>

      <!-- ========================= -->
      <!-- TAB: FUNIL DE VENDAS     -->
      <!-- ========================= -->
      <section v-if="activeTab === 'funnel'" class="tab-section">
        <div class="card full-width">
          <h3>Funil de Vendas</h3>
          <p class="subtitle">
            Visão detalhada do funil com base nos dados de leads, oportunidades e convertidos.
          </p>

          <div class="metrics-grid">
            <div class="metric-card">
              <span class="label">Leads</span>
              <strong class="value">{{ funnel.leads }}</strong>
            </div>
            <div class="metric-card">
              <span class="label">Oportunidades</span>
              <strong class="value">{{ funnel.opportunities }}</strong>
            </div>
            <div class="metric-card">
              <span class="label">Eficiência L → O</span>
              <strong class="value">{{ leadToOpp }}%</strong>
            </div>
            <div class="metric-card">
              <span class="label">Eficiência O → V</span>
              <strong class="value">{{ oppToConv }}%</strong>
            </div>
          </div>

          <p class="subtitle">
            Para um funil visual completo, use também a tela específica de Funil de Metas que já criamos.
          </p>
        </div>
      </section>

      <!-- ========================= -->
      <!-- TAB: ANÁLISE DETALHADA   -->
      <!-- ========================= -->
      <section v-if="activeTab === 'detailed'" class="tab-section">
        <div class="card full-width">
          <h3>Análise Detalhada</h3>
          <p class="subtitle">
            Aqui você pode aprofundar os indicadores, cruzar origens, responsáveis,
            metas e resultados para uma visão 360º.
          </p>
          <p>
            A ideia é espelhar a aba de “Análise Detalhada” do Lead2Buy, combinando
            dados do funil, metas, origens e ranking em blocos analíticos.
          </p>
        </div>
      </section>
    </div>
  </DefaultLayout>
</template>


<script setup>
import { ref, computed, onMounted } from 'vue'
import DefaultLayout from '@/layouts/DefaultLayout.vue'

import { useUserStore } from '@/stores/userStore'
import { useGoalsFunnelStore } from '@/stores/goalsFunnelStore'
import { useGoalsInsightsStore } from '@/stores/goalsInsightsStore'

// STORES
const userStore = useUserStore()
const funnelStore = useGoalsFunnelStore()
const insightsStore = useGoalsInsightsStore()

// STATE
const period = ref(new Date().toISOString().slice(0, 7))
const selectedUser = ref('')
const users = ref([])
const activeTab = ref('overview')

// LOADING / ERRO GLOBAL
const loading = computed(() =>
  funnelStore.loading || insightsStore.loading
)

const error = computed(() =>
  funnelStore.error || insightsStore.error
)

// DADOS PRINCIPAIS
const funnel = computed(() => funnelStore.funnel)
const insights = computed(() => insightsStore.insights)
const alerts = computed(() => insights.value.alerts ?? [])

// ERRO ESPECÍFICO DA IA
const insightsError = computed(() => !!insightsStore.error)

// ÚLTIMA ATUALIZAÇÃO
const lastUpdate = computed(() => {
  if (!insightsStore.lastUpdate) return ''
  return new Date(insightsStore.lastUpdate).toLocaleString('pt-BR')
})

// ===============================
// MÉTRICAS DE EFICIÊNCIA
// ===============================
function percent(a, b) {
  if (!a || a === 0) return 0
  return Number(((b / a) * 100).toFixed(1))
}

const leadToOpp = computed(() =>
  percent(funnel.value.leads, funnel.value.opportunities)
)

const oppToConv = computed(() =>
  percent(funnel.value.opportunities, funnel.value.converted)
)

const globalEff = computed(() =>
  percent(funnel.value.leads, funnel.value.converted)
)

// FORMATADOR DE VALORES
function format(value) {
  return Number(value || 0).toLocaleString('pt-BR', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

// ===============================
// FUNÇÕES DE CARREGAMENTO
// ===============================
async function reload() {
  await Promise.all([
    funnelStore.fetchFunnel(period.value, selectedUser.value || null),
    insightsStore.fetchInsights(period.value, selectedUser.value || null)
  ])
}

async function reloadInsights() {
  await insightsStore.fetchInsights(period.value, selectedUser.value || null)
}

// Placeholder para fallback manual
function usePreviousInsights() {
  // Aqui você pode implementar cache local se quiser
}

// ===============================
// ON MOUNT
// ===============================
onMounted(async () => {
  await userStore.loadUsers()
  users.value = userStore.users
  await reload()
})
</script>


<style scoped>
/* ========================= */
/* HEADER */
/* ========================= */
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 1rem;
}

.subtitle {
  font-size: 0.9rem;
  color: var(--text-color-muted);
}

.last-update {
  font-size: 0.75rem;
  color: var(--text-color-muted);
  margin-top: 0.25rem;
}

.actions {
  display: flex;
  gap: 0.5rem;
}

.filter-input {
  padding: 0.35rem 0.5rem;
  border-radius: 4px;
  border: 1px solid var(--ui-border);
}

/* ========================= */
/* TABS */
/* ========================= */
.tabs {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 1rem;
  border-bottom: 1px solid var(--ui-border);
}

.tab {
  padding: 0.5rem 0.75rem;
  border: none;
  background: transparent;
  cursor: pointer;
  font-size: 0.9rem;
  border-bottom: 2px solid transparent;
  transition: 0.2s ease;
}

.tab:hover {
  opacity: 0.7;
}

.tab.active {
  border-bottom-color: var(--primary-color);
  color: var(--primary-color);
  font-weight: 600;
}

/* ========================= */
/* ALERTAS INTELIGENTES */
/* ========================= */
.alerts {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
  margin: 0.75rem 0 1rem;
}

.alert {
  border-radius: 8px;
  padding: 0.6rem 0.75rem;
  font-size: 0.9rem;
  border: 1px solid transparent;
}

.alert-title {
  font-weight: 600;
}

.alert-description {
  font-size: 0.82rem;
  opacity: 0.9;
  margin-top: 0.15rem;
}

/* TIPOS DE ALERTA */
.alert-danger {
  background: rgba(220, 38, 38, 0.08);
  border-color: rgba(220, 38, 38, 0.4);
  color: #991b1b;
}

.alert-warning {
  background: rgba(234, 179, 8, 0.1);
  border-color: rgba(234, 179, 8, 0.6);
  color: #92400e;
}

.alert-info {
  background: rgba(59, 130, 246, 0.08);
  border-color: rgba(59, 130, 246, 0.4);
  color: #1d4ed8;
}

.alert-success {
  background: rgba(22, 163, 74, 0.08);
  border-color: rgba(22, 163, 74, 0.4);
  color: #166534;
}

/* ========================= */
/* LOADING */
/* ========================= */
.loading {
  padding: 1.5rem;
  font-size: 1rem;
  opacity: 0.9;
}

.spinner {
  width: 18px;
  height: 18px;
  border: 3px solid var(--primary-color);
  border-top-color: transparent;
  border-radius: 50%;
  display: inline-block;
  animation: spin 0.7s linear infinite;
  margin-right: 0.5rem;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}

/* ========================= */
/* ERRO */
/* ========================= */
.error {
  padding: 1rem;
  color: #dc2626;
}

/* ========================= */
/* CONTEÚDO */
/* ========================= */
.content {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

.tab-section {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}

/* ========================= */
/* MÉTRICAS */
/* ========================= */
.metrics-grid {
  display: grid;
  gap: 0.75rem;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
}

.metric-card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 0.75rem;
}

.metric-card .label {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

.metric-card .value {
  font-size: 1.3rem;
}

/* ========================= */
/* GRID 2 COLUNAS */
/* ========================= */
.grid-2 {
  display: grid;
  gap: 1rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}

/* ========================= */
/* CARDS */
/* ========================= */
.card {
  background: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 10px;
  padding: 1rem;
}

.full-width {
  grid-column: 1 / -1;
}

/* ========================= */
/* SEÇÕES INTERNAS */
/* ========================= */
.sub-section {
  margin-top: 0.5rem;
}

.sub-section h4 {
  margin-bottom: 0.25rem;
}

.sub-section ul {
  padding-left: 1rem;
}

/* CORES DE STATUS */
.good {
  color: #16a34a;
}
.bad {
  color: #dc2626;
}
.warn {
  color: #f59e0b;
}
.empty {
  opacity: 0.6;
  font-style: italic;
  font-size: 0.85rem;
}

/* ========================= */
/* RECOMENDAÇÕES */
/* ========================= */
.recommendations {
  list-style: none;
  padding-left: 0;
}

.recommendations li {
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--ui-border);
}

.rec-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.tag {
  font-size: 0.75rem;
  padding: 0.1rem 0.4rem;
  border-radius: 999px;
  background: rgba(59, 130, 246, 0.1);
  color: #1d4ed8;
}

.impact {
  font-size: 0.8rem;
  color: var(--text-color-muted);
}

/* ========================= */
/* AVISO IA INDISPONÍVEL */
/* ========================= */
.ia-warning-card {
  background: rgba(239, 68, 68, 0.08);
  border: 1px solid rgba(239, 68, 68, 0.4);
  border-radius: 10px;
  padding: 1rem;
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.ia-warning-card .actions {
  margin-top: 0.5rem;
}

.btn.secondary {
  background: transparent;
  border: 1px solid var(--ui-border);
  color: inherit;
}

/* ========================= */
/* INSIGHTS GERAIS */
/* ========================= */
.insights-general {
  display: grid;
  gap: 0.75rem;
  grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
}

.insights-general .item h4 {
  margin-bottom: 0.25rem;
}
</style>

