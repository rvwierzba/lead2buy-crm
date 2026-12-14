<template>
  <DefaultLayout>
    <div class="calendar-header">
      <h2>Agenda</h2>

      <div class="controls">
        <button @click="prevMonth">◀</button>
        <strong>{{ monthName }} / {{ year }}</strong>
        <button @click="nextMonth">▶</button>

        <button class="btn" @click="openCreateModal">+ Novo Evento</button>
      </div>
    </div>

    <CalendarGrid
      :month="month"
      :year="year"
      :events="calendar.events"
      @select-day="openCreateModalForDay"
      @select-event="openEditModal"
    />

    <BaseModal v-if="modalOpen" :title="selectedEvent ? 'Editar Evento' : 'Novo Evento'" @close="closeModal">
      <CalendarEventModal
        :event="selectedEvent"
        :date="selectedDate"
        :leadId="leadIdForModal"
        @saved="onSaved"
        @deleted="onDeleted"
      />
    </BaseModal>
  </DefaultLayout>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import DefaultLayout from '@/layouts/DefaultLayout.vue'
import CalendarGrid from '@/components/calendar/CalendarGrid.vue'
import CalendarEventModal from '@/components/calendar/CalendarEventModal.vue'
import BaseModal from '@/components/base/BaseModal.vue'
import { useCalendarStore } from '@/stores/calendarStore'

const calendar = useCalendarStore()
const route = useRoute()

const today = new Date()
const month = ref(today.getMonth() + 1)
const year = ref(today.getFullYear())

const modalOpen = ref(false)
const selectedEvent = ref(null)
const selectedDate = ref(null)
const leadIdForModal = ref(null)

const monthName = computed(() =>
  new Date(year.value, month.value - 1).toLocaleString('pt-BR', {
    month: 'long',
  }),
)

onMounted(() => {
  calendar.fetchEvents(month.value, year.value)
  const leadId = route.query.leadId
  if (leadId) {
    leadIdForModal.value = leadId
    openCreateModal()
  }
})

function prevMonth() {
  month.value--
  if (month.value < 1) {
    month.value = 12
    year.value--
  }
  calendar.fetchEvents(month.value, year.value)
}

function nextMonth() {
  month.value++
  if (month.value > 12) {
    month.value = 1
    year.value++
  }
  calendar.fetchEvents(month.value, year.value)
}

function openCreateModal() {
  selectedEvent.value = null
  selectedDate.value = null
  modalOpen.value = true
}

function openCreateModalForDay(date) {
  selectedEvent.value = null
  selectedDate.value = date
  modalOpen.value = true
}

function openEditModal(event) {
  selectedEvent.value = event
  selectedDate.value = null
  modalOpen.value = true
}

function closeModal() {
  modalOpen.value = false
}

function onSaved() {
  modalOpen.value = false
  calendar.fetchEvents(month.value, year.value)
}

function onDeleted() {
  modalOpen.value = false
  calendar.fetchEvents(month.value, year.value)
}
</script>

<style scoped>
.calendar-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}

.controls {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.btn {
  background: var(--primary-color);
  color: #fff;
  border: none;
  padding: 0.45rem 0.9rem;
  border-radius: 6px;
  cursor: pointer;
}
</style>
