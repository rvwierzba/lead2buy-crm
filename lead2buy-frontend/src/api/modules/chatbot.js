import apiClient from '../http'

export const chatbotApi = {
    converseWithChatbot(prompt) {
        return apiClient.post('/chatbot/converse', { prompt })
    },
    converseWithAttachment(prompt, file, userId) {
        const formData = new FormData()
        formData.append('prompt', prompt)
        formData.append('file', file)
        formData.append('userId', userId)
        return apiClient.post('/chatbot/converse-with-attachment', formData, {
            headers: { 'Content-Type': 'multipart/form-data' }
        })
    }
}
