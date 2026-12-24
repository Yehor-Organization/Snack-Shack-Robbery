# The game's website: a static Next.js export served by nginx. It builds the shared site parts from AppSkeleton (src/kit,
# see scripts/kit.mjs), which comes in as the "appskeleton" build context (docker-compose.yml).
FROM node:24-alpine AS build
WORKDIR /app

COPY --from=appskeleton Web /appskeleton/Web
ENV APPSKELETON_DIR=/appskeleton

COPY package.json package-lock.json ./
COPY scripts ./scripts
RUN npm ci

COPY . .

# Baked into the pages at build time (see src/lib/site.ts).
ARG NEXT_PUBLIC_SITE_URL
ARG NEXT_PUBLIC_CONTACT_EMAIL
ARG NEXT_PUBLIC_PLAY_STORE_URL
ARG NEXT_PUBLIC_APP_STORE_URL
ARG NEXT_PUBLIC_MAC_STORE_URL
ARG NEXT_PUBLIC_MS_STORE_URL
ENV NEXT_TELEMETRY_DISABLED=1
RUN npm run build

FROM nginx:1.31-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/out /usr/share/nginx/html
EXPOSE 80
