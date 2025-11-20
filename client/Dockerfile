# build stage (local): use node image to build (not used in Docker Compose by default)
FROM node:18 AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build -- --output-path=./dist/out

# runtime
FROM nginx:stable-alpine
COPY --from=build /app/dist/out /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
