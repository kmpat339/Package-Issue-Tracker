# Build stage
FROM node:18-alpine AS build
WORKDIR /app
COPY package-issue-tracker-ui/package*.json ./
RUN npm ci
COPY package-issue-tracker-ui/ .
RUN npm run build

# Production stage
FROM nginx:alpine
COPY --from=build /app/dist/package-issue-tracker-ui/browser /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
