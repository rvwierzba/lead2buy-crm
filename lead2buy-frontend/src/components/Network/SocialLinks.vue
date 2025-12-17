<template>
  <div class="social-links-container">

    <!-- ✅ WhatsApp -->
    <a
      v-if="contact.whatsapp"
      :href="`https://wa.me/${cleanedWhatsApp}`"
      target="_blank"
      title="WhatsApp"
      class="social-link whatsapp"
    >
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 448 512" class="social-icon">
        <path fill="currentColor"
          d="M380.9 97.1C339 55.1 283.2 32 223.9 32c-122.4 0-222 99.6-222 222 0 39.1 10.2 77.3 29.6 111L0 480l117.7-30.9c32.4 17.7 68.9 27 106.1 27h.1c122.3 0 224.1-99.6 224.1-222 0-59.3-25.2-115-67.1-157z" />
      </svg>
    </a>

    <!-- ✅ Facebook -->
    <a
      v-if="contact.facebook"
      :href="contact.facebook"
      target="_blank"
      title="Facebook"
      class="social-link facebook"
    >
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512" class="social-icon">
        <path fill="currentColor"
          d="M504 256C504 119 393 8 256 8S8 119 8 256c0 123.78 90.69 226.38 209.25 245V327.69h-63V256h63v-54.64c0-62.15 37-96.48 93.67-96.48 27.14 0 55.52 4.84 55.52 4.84v61h-31.28c-30.8 0-40.41 19.12-40.41 38.73V256h68.78l-11 71.69h-57.78V501C413.31 482.38 504 379.78 504 256z" />
      </svg>
    </a>

    <!-- ✅ Instagram -->
    <a
      v-if="contact.instagram"
      :href="contact.instagram"
      target="_blank"
      title="Instagram"
      class="social-link instagram"
    >
      <i class="fab fa-instagram social-icon"></i>
    </a>

    <!-- ✅ X (Twitter) -->
    <a
      v-if="contact.x"
      :href="contact.x"
      target="_blank"
      title="X (Twitter)"
      class="social-link x"
    >
      <i class="fab fa-x-twitter social-icon"></i>
    </a>

    <!-- ✅ YouTube -->
    <a
      v-if="contact.youtube"
      :href="contact.youtube"
      target="_blank"
      title="YouTube"
      class="social-link youtube"
    >
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 576 512" class="social-icon">
        <path fill="currentColor"
          d="M549.655 124.083c-6.281-23.65-24.787-42.276-48.284-48.597C458.781 64 288 64 288 64S117.22 64 74.629 75.486c-23.497 6.322-42.003 24.947-48.284 48.597-11.412 42.867-11.412 132.305-11.412 132.305s0 89.438 11.412 132.305c6.281 23.65 24.787 42.276 48.284 48.597C117.22 448 288 448 288 448s170.78 0 213.371-11.486c23.497-6.322 42.003-24.947 48.284-48.597 11.412-42.867 11.412-132.305 11.412-132.305s0-89.438-11.412-132.305zM232.615 354.708V157.292l157.056 98.708-157.056 98.708z" />
      </svg>
    </a>

  </div>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  contact: {
    type: Object,
    required: true,
  },
});

// ✅ Agora usa o campo correto: contact.whatsapp
const cleanedWhatsApp = computed(() => {
  return props.contact.whatsapp
    ? props.contact.whatsapp.replace(/\D/g, '')
    : '';
});
</script>

<style scoped>
.social-links-container {
  display: flex;
  gap: 0.75rem;
  align-items: center;
}
.social-link {
  color: var(--color-text-mute);
  transition: color 0.2s ease;
}
.social-icon {
  width: 1.25rem;
  height: 1.25rem;
}
.whatsapp:hover { color: #25D366; }
.facebook:hover { color: #1877F2; }
.instagram:hover { color: #E1306C; }
.x:hover { color: #000000; }
.youtube:hover { color: #FF0000; }
</style>
