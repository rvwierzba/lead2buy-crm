FROM nginx:alpine

# Remove a configuração padrão do Nginx
RUN rm /etc/nginx/conf.d/default.conf

# Expor portas HTTP e HTTPS
EXPOSE 80 443

# Inicia o Nginx
CMD ["nginx", "-g", "daemon off;"]
