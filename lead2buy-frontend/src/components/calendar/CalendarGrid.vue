<template>
  <div class="calendar-grid">
    <div class="weekdays">
      <div v-for="d in days" :key="d" class="weekday">{{ d }}</div>
    </div>

    <div class="days">
      <div
        v-for="day in calendarDays"
        :key="day.date"
        class="day"
        :class="{ today: day.isToday }"
        @click="$emit('select-day', day.date)"
      >
        <div class="date">{{ day.day }}</div>

        <div class="events">
          <div
            v-for="ev in day.events"
            :key="ev.id"
            class="event"
            @click.stop="$emit('select-event', ev)"
          >
            {{ ev.title }}
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  month: Number,
  year: Number,
  events: Array,
})

const days = ['Dom', 'Seg', 'Ter', 'Qua', 'Qui', 'Sex', 'Sáb']

const calendarDays = computed(() => {
  const result = []
  const firstDay = new Date(props.year, props.month - 1, 1)
  const lastDay = new Date(props.year, props.month, 0)
  const today = new Date()

  for (let d = 1; d <= lastDay.getDate(); d++) {
    const date = new Date(props.year, props.month - 1, d)
    const dateStr = date.toISOString().split('T')[0]

    result.push({
      day: d,
      date: dateStr,
      isToday:
        date.getDate() === today.getDate() &&
        date.getMonth() === today.getMonth() &&
        date.getFullYear() === today.getFullYear(),
      events: props.events.filter((e) => e.date === dateStr),
    })
  }

  return result
})
</script>

<style scoped>
.calendar-grid {
  display: flex;
  flex-direction: column;
  gap: 0.5rem;
}

.weekdays {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  text-align: center;
  font-weight: bold;
}

.days {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 0.35rem;
}

.day {
  padding: 0.5rem;
  border: 1px solid var(--ui-border);
  border-radius: 6px;
  cursor: pointer;
  min-height: 90px;
  display: flex;
  flex-direction: column;
}

.day.today {
  background: rgba(0, 120, 255, 0.15);
  border-color: var(--primary-color);
}

.date {
  font-weight: bold;
}

.event {
  background: var(--primary-color);
  color: #fff;
  padding: 0.15rem 0.3rem;
  border-radius: 4px;
  margin-top: 0.25rem;
  font-size: 0.75rem;
  cursor: pointer;
}
</style>
