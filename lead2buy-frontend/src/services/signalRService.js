import * as signalR from "@microsoft/signalr";
import { useAuthStore } from "@/stores/authStore";

const DEFAULT_HUB_URL = "/hubs/notifications";

class SignalRService {
    constructor() {
        this.connection = null;
        this.startPromise = null;
    }

    getAuthToken() {
        const authStore = useAuthStore();
        const token = authStore.getToken?.() || authStore.token;
        return token ? token.toString().trim() : null;
    }

    startConnection(hubUrl = DEFAULT_HUB_URL) {
        const token = this.getAuthToken();

        if (!token) {
            console.log(`SignalR: Token não encontrado. Conexão não iniciada.`);
            return Promise.reject("Token não encontrado.");
        }

        if (this.connection && this.startPromise) {
            return this.startPromise;
        }

        if (typeof hubUrl !== "string") {
            console.error("SignalR: hubUrl inválido em startConnection:", hubUrl);
            return Promise.reject("hubUrl inválido");
        }

        const fullHubUrl = `https://crm.rvwtech.com.br${hubUrl.startsWith("/") ? hubUrl : `/${hubUrl}`
            }`;

        this.connection = new signalR.HubConnectionBuilder()
            .withUrl(fullHubUrl, {
                accessTokenFactory: () => token,
            })
            .withAutomaticReconnect()
            .build();

        this.startPromise = this.connection
            .start()
            .then(() => {
                console.log(`✅ SignalR conectado em ${fullHubUrl}`);
            })
            .catch((err) => {
                console.error(`❌ Erro ao conectar no hub ${fullHubUrl}:`, err);
                this.connection = null;
                this.startPromise = null;
                return Promise.reject(err);
            });

        return this.startPromise;
    }

    /**
     * Uso correto:
     * signalRService.on("ReceiveNotification", (data) => { ... })
     */
    async on(methodName, callback) {
        if (typeof methodName !== "string") {
            console.error("SignalR: methodName inválido em on():", methodName);
            throw new Error("methodName inválido");
        }
        if (typeof callback !== "function") {
            console.error("SignalR: callback inválido em on():", callback);
            throw new Error("callback inválido");
        }

        if (!this.startPromise) {
            await this.startConnection();
        } else {
            await this.startPromise;
        }

        if (this.connection) {
            this.connection.on(methodName, callback);
        }
    }

    /**
     * Uso:
     * await signalRService.invoke("AlgumMetodoDoHub", [arg1, arg2])
     */
    async invoke(methodName, args = []) {
        if (!this.startPromise) {
            await this.startConnection();
        } else {
            await this.startPromise;
        }

        if (this.connection) {
            return this.connection.invoke(methodName, ...args);
        }
    }

    async stopConnection() {
        if (this.connection) {
            try {
                await this.connection.stop();
                console.log("🔌 SignalR desconectado");
            } catch (err) {
                console.error("❌ Erro ao desconectar SignalR:", err);
            } finally {
                this.connection = null;
                this.startPromise = null;
            }
        }
    }
}

export default new SignalRService();
