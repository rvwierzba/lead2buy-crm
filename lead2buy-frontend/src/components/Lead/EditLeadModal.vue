<template>
  <div class="modal-overlay" @click.self="$emit('close')">
    <div class="modal-content">

      <!-- ✅ Título dinâmico -->
      <h3>{{ isEditMode ? "Editar Lead" : "Novo Lead" }}</h3>

      <form @submit.prevent="submitForm">

        <!-- ✅ Nome -->
        <div class="form-group">
          <label for="name">Nome</label>
          <input type="text" v-model="editableLead.name" required />
        </div>

        <!-- ✅ Telefone -->
        <div class="form-group">
          <label for="phone">Telefone</label>
          <input type="text" v-model="editableLead.phone" required />
        </div>

        <!-- ✅ WhatsApp -->
        <div class="form-group">
          <label for="whatsapp">WhatsApp</label>
          <input type="text" v-model="editableLead.whatsapp" />
        </div>

        <!-- ✅ Email -->
        <div class="form-group">
          <label for="email">Email</label>
          <input type="email" v-model="editableLead.email" />
        </div>

        <!-- ✅ Origem -->
        <div class="form-group">
          <label for="source">Origem</label>
          <input type="text" v-model="editableLead.source" />
        </div>

        <!-- ✅ Interesse -->
        <div class="form-group">
          <label for="interest">Interesse</label>
          <input type="text" v-model="editableLead.interest" />
        </div>

        <!-- ✅ Estágio do Funil -->
        <div class="form-group">
          <label for="funnelStageId">Estágio do Funil</label>
          <select v-model="editableLead.funnelStageId">
            <option disabled value="">Selecione...</option>
            <option
              v-for="stage in funnelStages"
              :key="stage.id"
              :value="stage.id"
            >
              {{ stage.name }}
            </option>
          </select>
        </div>

        <!-- ✅ Responsável -->
        <div class="form-group">
          <label for="responsibleUserId">Responsável</label>
          <select v-model="editableLead.responsibleUserId">
            <option disabled value="">Selecione...</option>
            <option
              v-for="user in users"
              :key="user.id"
              :value="user.id"
            >
              {{ user.name }}
            </option>
          </select>
        </div>

        <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>

        <div class="form-actions">
          <button type="button" class="btn-cancel" @click="$emit('close')">
            Cancelar
          </button>

          <button type="submit" class="btn-submit">
            {{ isEditMode ? "Salvar Alterações" : "Criar Lead" }}
          </button>
        </div>
      </form>

    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed, onMounted } from 'vue';
import apiService from '@/services/apiService';

const props = defineProps({
  contact: {
    type: Object,
    required: false,
    default: null
  }
});

const emit = defineEmits(['close', 'lead-updated', 'lead-created']);

const editableLead = ref({
  name: "",
  phone: "",
  whatsapp: "",
  email: "",
  source: "",
  interest: "",
  funnelStageId: "",
  responsibleUserId: ""
});

const funnelStages = ref([]);
const users = ref([]);
const errorMessage = ref("");

// ✅ Detecta se é edição
const isEditMode = computed(() => !!props.contact);

// ✅ Carrega estágios do funil e usuários
onMounted(async () => {
  try {
    const stagesRes = await apiService.getFunnelStages();
    funnelStages.value = stagesRes.data;

    const usersRes = await apiService.getUsers();
    users.value = usersRes.data;
  } catch (err) {
    console.error("Erro ao carregar dados auxiliares:", err);
  }
});

// ✅ Preenche o formulário quando o lead muda
watch(
  () => props.contact,
  (newVal) => {
    if (newVal) {
      editableLead.value = {
        id: newVal.id,
        name: newVal.name,
        phone: newVal.phone,
        whatsapp: newVal.whatsapp,
        email: newVal.email,
        source: newVal.source,
        interest: newVal.interest,
        funnelStageId: newVal.funnelStageId,
        responsibleUserId: newVal.responsibleUserId
      };
    } else {
      editableLead.value = {
        name: "",
        phone: "",
        whatsapp: "",
        email: "",
        source: "",
        interest: "",
        funnelStageId: "",
        responsibleUserId: ""
      };
    }
  },
  { immediate: true }
);

const submitForm = async () => {
  try {
    if (isEditMode.value) {
      await apiService.updateLead(editableLead.value.id, editableLead.value);
      emit("lead-updated");
    } else {
      await apiService.createLead(editableLead.value);
      emit("lead-created");
    }

    emit("close");

  } catch (error) {
    errorMessage.value = isEditMode.value
      ? "Falha ao atualizar o lead."
      : "Falha ao criar o lead.";

    console.error("Erro no formulário de lead:", error);
  }
};
</script>

<style scoped>
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.7);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
}

.modal-content {
  background: var(--ui-bg);
  color: var(--text-color);
  padding: 2rem;
  border-radius: 12px;
  width: 100%;
  max-width: 500px;
  border: 1px solid var(--ui-border);
}

h3 {
  color: var(--text-color);
  margin-top: 0;
}

.form-group {
  margin-bottom: 1rem;
}

label {
  display: block;
  margin-bottom: 0.5rem;
  font-weight: 600;
  color: var(--text-color);
}

input, textarea, select {
  width: 100%;
  padding: 10px;
  border: 1px solid var(--ui-border);
  background-color: var(--bg-color);
  color: var(--text-color);
  border-radius: 8px;
  box-sizing: border-box;
}

textarea {
  resize: vertical;
  min-height: 80px;
}

.form-actions {
  margin-top: 1.5rem;
  display: flex;
  justify-content: flex-end;
  gap: 1rem;
}

.btn-cancel {
  padding: 10px 20px;
  border: 1px solid var(--ui-border);
  background-color: transparent;
  color: var(--text-color);
  border-radius: 8px;
  cursor: pointer;
}

.btn-submit {
  padding: 10px 20px;
  border: none;
  background-color: var(--primary-color);
  color: white;
  border-radius: 8px;
  cursor: pointer;
}

.error-message {
  color: #e74c3c;
  margin-top: 1rem;
  text-align: center;
}
</style>
