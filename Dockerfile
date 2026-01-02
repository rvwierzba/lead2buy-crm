# ------------------------------------------------------
# Dockerfile para servir o frontend via Nginx
# (sem build interno — usa o dist do host)
# ------------------------------------------------------

FROM nginx:alpine

# Remove a configuração padrão do Nginx
RUN rm /etc/nginx/conf.d/default.conf

# Copia a configuração customizada do Nginx
COPY deployment/nginx/lead2buy-api.conf /etc/nginx/conf.d/default.conf

# Expor portas HTTP e HTTPS
EXPOSE 80 443

# Inicia o Nginx
CMD ["nginx", "-g", "daemon off;"]
