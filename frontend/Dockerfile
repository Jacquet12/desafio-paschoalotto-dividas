FROM node:20-alpine AS build
WORKDIR /app

ARG API_URL=http://localhost:8080
ENV API_URL=$API_URL

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN sed -i "s|http://localhost:8080|${API_URL}|g" src/environments/environment.prod.ts && \
    npm run build -- --configuration production

FROM nginx:alpine AS final
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/frontend/browser /usr/share/nginx/html
EXPOSE 80
