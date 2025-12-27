import { useNotificationStore } from '@/stores/notificationStore'

function getStore() {
    // garante que sempre pega a instância atual da store
    return useNotificationStore()
}

export function notifySuccess(message) {
    const store = getStore()
    store.pushToast({ type: 'success', message })
}

export function notifyError(message) {
    const store = getStore()
    store.pushToast({ type: 'error', message })
}

export function notifyInfo(message) {
    const store = getStore()
    store.pushToast({ type: 'info', message })
}
