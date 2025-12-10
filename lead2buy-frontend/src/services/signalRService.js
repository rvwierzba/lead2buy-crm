import * as signalR from "@microsoft/signalr";
import { useAuthStore } from "@/stores/authStore";

class SignalRService {
    constructor() {
        this.connections = {};
        this.startPromises = {};
    }

    startConnection(hubUrl = "/hubs/notifications") {
        const authStore = useAuthStore();
        const token = authStore.getToken(); // ✅ usa sempre o getter

        if (!token) {
            console.log(`SignalR: Token não encontrado. Conexão para ${hubUrl} não iniciada.`);
            return Promise.reject("Token não encontrado.");
        }

        if (this.connections[hubUrl]) {
            return this.startPromises[hubUrl];
        }

        // ✅ garantir URL absoluta correta
        // Em produção, use sempre o domínio completo:
        const fullHubUrl = `https://crm.rvwtech.com.br${hubUrl.startsWith("/") ? hubUrl : `/${hubUrl}`}`;

        const connection = new signalR.HubConnectionBuilder()
            .withUrl(fullHubUrl, {
                accessTokenFactory: () => token.trim()
            })
            .withAutomaticReconnect()
            .build();

        this.connections[hubUrl] = connection;

        this.startPromises[hubUrl] = connection.start()
            .then(() => console.log(`✅ SignalR conectado em ${fullHubUrl}`))
            .catch(err => {
                console.error(`❌ Erro ao conectar no hub ${fullHubUrl}:`, err);
                this.connections[hubUrl] = null;
                this.startPromises[hubUrl] = null;
                return Promise.reject(err);
            });

        return this.startPromises[hubUrl];
    }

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

    stopConnection(hubUrl = "/hubs/notifications") {
        if (this.connections[hubUrl]) {
            this.connections[hubUrl].stop();
            this.connections[hubUrl] = null;
            this.startPromises[hubUrl] = null;
            console.log(`🔌 SignalR desconectado de ${hubUrl}`);
        }
    }

    stopAllConnections() {
        Object.keys(this.connections).forEach(hubUrl => {
            this.stopConnection(hubUrl);
        });
    }
}

export default new SignalRService();
