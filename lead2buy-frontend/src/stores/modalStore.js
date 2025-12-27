import { defineStore } from 'pinia'
import { ref } from 'vue'

export const useModalStore = defineStore('modal', () => {
    const visible = ref(false)
    const title = ref('')
    const content = ref(null)
    const footer = ref(null)

    function open({ title: t, content: c, footer: f }) {
        title.value = t
        content.value = c
        footer.value = f
        visible.value = true
    }

    function close() {
        visible.value = false
    }

    return { visible, title, content, footer, open, close }
})
