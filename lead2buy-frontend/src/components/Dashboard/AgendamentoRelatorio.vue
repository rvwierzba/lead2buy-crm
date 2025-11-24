<template>
  <div class="agendamento-relatorio">
    <h3>Agendar Relatório</h3>

    <form @submit.prevent="agendar">
      <div class="form-group">
        <label>Frequência:</label>
        <select v-model="frequencia">
          <option value="diario">Diário</option>
          <option value="semanal">Semanal</option>
          <option value="mensal">Mensal</option>
        </select>
      </div>

      <div class="form-group">
        <label>Formato:</label>
        <select v-model="formato">
          <option value="pdf">PDF</option>
          <option value="csv">CSV</option>
        </select>
      </div>

      <div class="form-group">
        <label>E-mail de destino:</label>
        <input type="email" v-model="email" required />
      </div>

      <div class="form-group">
        <label>Filtros:</label>
        <p>Período: Últimos {{ periodo }} dias</p>
        <p>Origem: {{ origem || 'Todas' }}</p>
        <p>Status: {{ status || 'Todos' }}</p>
      </div>

      <button type="submit" class="btn-agendar">📅 Agendar</button>
    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import { useToast } from 'vue-toastification';
import apiService from '@/services/apiService';

const toast = useToast();

const props = defineProps({
  periodo: String,
  origem: String,
  status: String
});

const frequencia = ref('semanal');
const formato = ref('pdf');
const email = ref('');

const agendar = async () => {
  try {
    await apiService.scheduleReport({
      frequencia: frequencia.value,
      formato: formato.value,
      email: email.value,
      filtros: {
        periodo: props.periodo,
        origem: props.origem,
        status: props.status
      }
    });
    toast.success('Agendamento realizado com sucesso!');
  } catch (error) {
    toast.error('Erro ao agendar relatório.');
    console.error(error);
  }
};
</script>

<style scoped>
.agendamento-relatorio {
  background-color: var(--ui-bg);
  border: 1px solid var(--ui-border);
  border-radius: 12px;
  padding: 1.5rem;
  margin-top: 2rem;
}
.form-group {
  margin-bottom: 1rem;
}
label {
  font-weight: 600;
  color: var(--text-color);
}
input,
select {
  width: 100%;
  padding: 8px;
  border-radius: 8px;
  border: 1px solid var(--ui-border);
  background-color: var(--bg-color);
  color: var(--text-color);
}
.btn-agendar {
  padding: 10px 16px;
  background-color: var(--primary-color);
  color: white;
  border: none;
  border-radius: 8px;
  font-weight: bold;
  cursor: pointer;
}
</style>
