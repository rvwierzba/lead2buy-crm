import * as signalR from '@microsoft/signalr'
import { useAuthStore } from '@/stores/authStore'
import { useLeadStore } from '@/stores/leadStore'
import { useTaskStore } from '@/stores/taskStore'
import { useChatStore } from '@/stores/chatStore'
import { useCalendarStore } from '@/stores/calendarStore'
import { useFileStore } from '@/stores/fileStore'
import { useProposalStore } from '@/stores/proposalStore'
import { notifySuccess, notifyInfo } from '@/utils/toast'

class SignalRService {
    connection = null
    started = false

    getHubUrl() {
        const base = import.meta.env.VITE_API_URL || ''
        return base.replace('/api', '') + '/hubs/notifications'
    }

    start() {
        if (this.started) return

        const authStore = useAuthStore()
        const token = authStore.getToken()

        if (!token) {
            console.warn('SignalR não iniciado: sem token')
            return
        }

        this.connection = new signalR.HubConnectionBuilder()
            .withUrl(this.getHubUrl(), {
                accessTokenFactory: () => authStore.getToken()
            })
            .withAutomaticReconnect()
            .build()

        this.registerEvents()

        this.connection.onreconnected(() => {
            console.log('🔄 SignalR reconectado')
        })

        this.connection
            .start()
            .then(() => {
                this.started = true
                console.log('✅ SignalR conectado')
            })
            .catch((err) => {
                console.error('❌ Erro ao conectar SignalR:', err)
            })
    }

    stop() {
        if (!this.connection) return
        this.connection.stop()
        this.connection = null
        this.started = false
    }

    on(event, callback) {
        if (!this.connection) {
            this.start()
            setTimeout(() => {
                this.connection?.on(event, callback)
            }, 500)
            return
        }
        this.connection.on(event, callback)
    }

    /* ✅ REGISTRO DE EVENTOS DO BACKEND */
    registerEvents() {
        const auth = useAuthStore()
        const leadStore = useLeadStore()
        const taskStore = useTaskStore()
        const chatStore = useChatStore()
        const calendarStore = useCalendarStore()
        const fileStore = useFileStore()
        const proposalStore = useProposalStore()

        if (!this.connection) return

        /* -----------------------------
         ✅ LEADS
        ------------------------------*/
        this.connection.on('LeadCreated', (lead) => {
            leadStore.addLead(lead)
            if (auth.can('gestor')) notifySuccess(`Novo lead criado: ${lead.name}`)
        })

        this.connection.on('LeadUpdated', (lead) => {
            leadStore.updateLeadLocal(lead)
            notifyInfo(`Lead atualizado: ${lead.name}`)
        })

        this.connection.on('LeadDeleted', (leadId) => {
            leadStore.removeLead(leadId)
            if (auth.can('gestor')) notifyInfo(`Lead removido`)
        })

        /* -----------------------------
         ✅ TAREFAS
        ------------------------------*/
        this.connection.on('TaskCreated', (task) => {
            taskStore.addTask(task)
            if (auth.can('vendedor')) notifySuccess(`Nova tarefa: ${task.title}`)
        })

        this.connection.on('TaskUpdated', (task) => {
            taskStore.updateTaskLocal(task)
            notifyInfo(`Tarefa atualizada: ${task.title}`)
        })

        this.connection.on('TaskDeleted', (taskId) => {
            taskStore.removeTask(taskId)
            if (auth.can('gestor')) notifyInfo(`Tarefa concluída`)
        })

        /* -----------------------------
         ✅ CHAT EM TEMPO REAL
        ------------------------------*/
        this.connection.on('MessageReceived', (msg) => {
            chatStore.receiveMessage(msg)

            const isActive = chatStore.activeConversationId === msg.conversationId
            const isMine = msg.userId === auth.user?.id

            if (!isActive && !isMine) {
                notifyInfo(`Nova mensagem de ${msg.userName}: ${msg.text}`)
            }
        })

        /* -----------------------------
         ✅ CALENDÁRIO / AGENDA
        ------------------------------*/
        this.connection.on('EventCreated', (event) => {
            calendarStore.addEventRealtime(event)

            if (auth.can('vendedor') || auth.can('gestor'))
                notifySuccess(`Novo evento: ${event.title}`)
        })

        this.connection.on('EventUpdated', (event) => {
            calendarStore.updateEventRealtime(event)
            notifyInfo(`Evento atualizado: ${event.title}`)
        })

        this.connection.on('EventDeleted', (eventId) => {
            calendarStore.removeEventRealtime(eventId)
            notifyInfo(`Evento removido`)
        })

        /* -----------------------------
         ✅ ARQUIVOS DO LEAD
        ------------------------------*/
        this.connection.on('FileUploaded', (file) => {
            fileStore.addFileRealtime(file)

            if (auth.can('vendedor') || auth.can('gestor'))
                notifySuccess(`Novo arquivo enviado: ${file.name}`)
        })

        this.connection.on('FileDeleted', (fileId) => {
            fileStore.removeFileRealtime(fileId)
            notifyInfo(`Arquivo removido`)
        })

        /* -----------------------------
         ✅ PROPOSTAS
        ------------------------------*/
        this.connection.on('ProposalCreated', (proposal) => {
            proposalStore.addProposalRealtime(proposal)

            if (auth.can('vendedor') || auth.can('gestor'))
                notifySuccess(`Nova proposta criada: ${proposal.title}`)
        })

        this.connection.on('ProposalUpdated', (proposal) => {
            proposalStore.updateProposalRealtime(proposal)
            notifyInfo(`Proposta atualizada: ${proposal.title}`)
        })

        this.connection.on('ProposalStatusChanged', (proposal) => {
            proposalStore.updateProposalRealtime(proposal)
            notifyInfo(`Status atualizado: ${proposal.title} → ${proposal.status}`)
        })

        this.connection.on('ProposalDeleted', (proposalId) => {
            proposalStore.removeProposalRealtime(proposalId)
            notifyInfo(`Proposta removida`)
        })
    }
}

export default new SignalRService()
