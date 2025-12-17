<template>
  <div class="modal-overlay" @click.self="$emit('close')">
    <div class="modal-content">
      <h3>{{ isEditMode ? 'Editar Contato' : 'Adicionar Contato' }}</h3>

      <form @submit.prevent="submitForm">
        
        <div class="form-group">
          <label for="name">Nome</label>
          <input type="text" id="name" v-model="form.name" required>
        </div>

        <div class="form-group">
          <label for="email">Email</label>
          <input type="email" id="email" v-model="form.email">
        </div>

        <div class="form-group">
          <label for="phone">Telefone</label>
          <input type="tel" id="phone" v-model="form.phone">
        </div>

        <div class="form-group">
          <label for="whatsapp">WhatsApp</label>
          <input type="tel" id="whatsapp" v-model="form.whatsapp">
        </div>

        <div class="form-group">
          <label for="facebook">Facebook</label>
          <input type="url" id="facebook" v-model="form.facebook">
        </div>

        <div class="form-group">
          <label for="instagram">Instagram</label>
          <input type="url" id="instagram" v-model="form.instagram">
        </div>

        <div class="form-group">
          <label for="x">X (Twitter)</label>
          <input type="url" id="x" v-model="form.x">
        </div>

        <div class="form-group">
          <label for="youtube">YouTube</label>
          <input type="url" id="youtube" v-model="form.youtube">
        </div>

        <div class="form-group">
          <label for="description">Notas</label>
          <textarea id="description" v-model="form.description"></textarea>
        </div>

        <div class="form-actions">
          <button type="button" class="btn-cancel" @click="$emit('close')">
            <i class="fas fa-times"></i> Cancelar
          </button>

          <button type="submit" class="btn-submit">
            <i class="fas fa-save"></i> Salvar
          </button>
        </div>

        <p v-if="errorMessage" class="error-message">{{ errorMessage }}</p>

      </form>
    </div>
  </div>
</template>

<script setup>
import { ref, watch, computed } from 'vue';
import apiService from '@/services/apiService';

const props = defineProps({
  contact: {
    type: Object,
    default: null
  }
});

const emit = defineEmits(['close', 'saved']);

const form = ref({
  name: '',
  email: '',
  phone: '',
  whatsapp: '',
  facebook: '',
  instagram: '',
  x: '',
  youtube: '',
  description: ''
});

const errorMessage = ref('');

const isEditMode = computed(() => !!props.contact);

watch(
  () => props.contact,
  (newVal) => {
    if (newVal) {
      form.value = { ...newVal };
    } else {
      form.value = {
        name: '',
        email: '',
        phone: '',
        whatsapp: '',
        facebook: '',
        instagram: '',
        x: '',
        youtube: '',
        description: ''
      };
    }
  },
  { immediate: true }
);

const submitForm = async () => {
  errorMessage.value = '';

  try {
    if (isEditMode.value) {
      await apiService.updateNetworkContact(props.contact.id, form.value);
    } else {
      await apiService.createNetworkContact(form.value);
    }

    emit('saved');
    emit('close');

  } catch (error) {
    errorMessage.value = 'Erro ao salvar o contato. Verifique os campos e tente novamente.';
    console.error('Erro na API:', error.response?.data || error.message);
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

input, textarea {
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
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.btn-submit {
  padding: 10px 20px;
  border: none;
  background-color: var(--primary-color);
  color: white;
  border-radius: 8px;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.error-message {
  color: #e74c3c;
  margin-top: 1rem;
  text-align: center;
}
</style>
