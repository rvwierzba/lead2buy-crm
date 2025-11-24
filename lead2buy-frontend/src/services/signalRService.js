import * as signalR from "@microsoft/signalr";
import { useAuthStore } from '@/stores/authStore';

class SignalRService {
    constructor() {
        this.connections = {}; // permite múltiplos hubs
        this.startPromises = {};
    }

    startConnection(hubUrl = "/notificationHub") {
        const authStore = useAuthStore();
        const token = authStore.token;

        if (!token) {
            console.log(`SignalR: Token não encontrado. Conexão para ${hubUrl} não iniciada.`);
            return Promise.reject("Token não encontrado.");
        }

        // Evita recriar conexão se já existir
        if (this.connections[hubUrl]) {
            return this.startPromises[hubUrl];
        }

        const connection = new signalR.HubConnectionBuilder()
            .withUrl(hubUrl, {
                accessTokenFactory: () => token
            })
            .withAutomaticReconnect()
            .build();

        this.connections[hubUrl] = connection;

        this.startPromises[hubUrl] = connection.start()
            .then(() => console.log(`SignalR conectado em ${hubUrl}`))
            .catch(err => {
                console.error(`Erro ao conectar no hub ${hubUrl}:`, err);
                this.connections[hubUrl] = null;
                this.startPromises[hubUrl] = null;
                return Promise.reject(err);
            });

        return this.startPromises[hubUrl];
    }

    // Registrar listener em um hub específico
    async on(hubUrl, methodName, newMethod) {
        if (!this.startPromises[hubUrl]) {
            await this.startConnection(hubUrl);
        } else {
            await this.startPromises[hubUrl];
        }

        if (this.connections[hubUrl]) {
            this.connections[hubUrl].on(methodName, newMethod);
        }
    }

    // Enviar mensagem para o hub (se precisar no futuro)
    async invoke(hubUrl, methodName, ...args) {
        if (!this.startPromises[hubUrl]) {
            await this.startConnection(hubUrl);
        } else {
            await this.startPromises[hubUrl];
        }

        if (this.connections[hubUrl]) {
            return this.connections[hubUrl].invoke(methodName, ...args);
        }
    }

    // Encerrar conexão de um hub específico
    stopConnection(hubUrl = "/notificationHub") {
        if (this.connections[hubUrl]) {
            this.connections[hubUrl].stop();
            this.connections[hubUrl] = null;
            this.startPromises[hubUrl] = null;
            console.log(`SignalR desconectado de ${hubUrl}`);
        }
    }

    // Encerrar todas as conexões
    stopAllConnections() {
        Object.keys(this.connections).forEach(hubUrl => {
            this.stopConnection(hubUrl);
        });
    }
}

export default new SignalRService();
