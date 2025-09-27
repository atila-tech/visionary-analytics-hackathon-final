# Guia de Deployment - Sistema de Análise de Vídeo

## Pré-requisitos

### Software Necessário
- Docker 20.10 ou superior
- Docker Compose 1.29 ou superior
- .NET 8 SDK (para desenvolvimento local)
- Git

### Recursos de Sistema
- **CPU**: Mínimo 4 cores (recomendado 8 cores para performance otimizada)
- **RAM**: Mínimo 8GB (recomendado 16GB)
- **Armazenamento**: Mínimo 20GB de espaço livre
- **Rede**: Portas 5001, 5002, 5672, 15672 disponíveis

## Deployment com Docker Compose (Recomendado)

### 1. Preparação do Ambiente

```bash
# Clonar o repositório
git clone <repository-url>
cd visionary-analytics

# Verificar se Docker está funcionando
docker --version
docker-compose --version
```

### 2. Configuração de Variáveis de Ambiente

Criar arquivo `.env` na raiz do projeto:

```env
# RabbitMQ Configuration
RABBITMQ_DEFAULT_USER=guest
RABBITMQ_DEFAULT_PASS=guest

# Upload Configuration
UPLOAD_PATH=/app/uploads
MAX_FILE_SIZE=500MB

# Logging Level
LOGGING_LEVEL=Information
```

### 3. Execução do Sistema

```bash
# Build e execução de todos os serviços
docker-compose up --build

# Execução em background
docker-compose up -d --build

# Verificar status dos containers
docker-compose ps

# Visualizar logs
docker-compose logs -f
```

### 4. Verificação da Instalação

Após a execução, verificar se todos os serviços estão funcionando:

- **VideoUpload.API**: http://localhost:5001/swagger
- **ResultQuery.API**: http://localhost:5002/swagger
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

## Deployment Local para Desenvolvimento

### 1. Instalação de Dependências

```bash
# Restaurar pacotes NuGet
dotnet restore

# Instalar FFmpeg (Ubuntu/Debian)
sudo apt update && sudo apt install -y ffmpeg

# Instalar FFmpeg (Windows com Chocolatey)
choco install ffmpeg

# Instalar FFmpeg (macOS com Homebrew)
brew install ffmpeg
```

### 2. Configuração do RabbitMQ

```bash
# Executar RabbitMQ via Docker
docker run -d --name rabbitmq \
  -p 5672:5672 \
  -p 15672:15672 \
  -e RABBITMQ_DEFAULT_USER=guest \
  -e RABBITMQ_DEFAULT_PASS=guest \
  rabbitmq:3-management
```

### 3. Execução dos Serviços

Abrir três terminais separados:

**Terminal 1 - VideoUpload.API:**
```bash
cd src/VideoUpload.API
dotnet run --urls "http://localhost:5001"
```

**Terminal 2 - VideoProcessing.Service:**
```bash
cd src/VideoProcessing.Service
dotnet run
```

**Terminal 3 - ResultQuery.API:**
```bash
cd src/ResultQuery.API
dotnet run --urls "http://localhost:5002"
```

## Deployment em Produção

### 1. Preparação para Produção

#### Configurações de Segurança
```yaml
# docker-compose.prod.yml
version: '3.8'

services:
  rabbitmq:
    environment:
      RABBITMQ_DEFAULT_USER: ${RABBITMQ_USER}
      RABBITMQ_DEFAULT_PASS: ${RABBITMQ_PASS}
    ports:
      - "5672:5672"
      # Remover porta de management em produção
      # - "15672:15672"

  video-upload-api:
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:5001
    restart: unless-stopped

  video-processing-service:
    environment:
      - DOTNET_ENVIRONMENT=Production
    restart: unless-stopped

  result-query-api:
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:5002
    restart: unless-stopped
```

#### Variáveis de Ambiente de Produção
```env
# .env.production
RABBITMQ_USER=production_user
RABBITMQ_PASS=secure_password_here
UPLOAD_PATH=/data/uploads
LOGGING_LEVEL=Warning
```

### 2. Execução em Produção

```bash
# Usar configuração de produção
docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d --build

# Configurar proxy reverso (Nginx exemplo)
sudo apt install nginx

# Configurar SSL/TLS
sudo certbot --nginx -d api.visionary-analytics.com
```

### 3. Configuração de Proxy Reverso (Nginx)

```nginx
# /etc/nginx/sites-available/visionary-analytics
server {
    listen 80;
    server_name api.visionary-analytics.com;

    location /upload/ {
        proxy_pass http://localhost:5001/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        client_max_body_size 500M;
    }

    location /query/ {
        proxy_pass http://localhost:5002/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

## Monitoramento e Manutenção

### 1. Comandos Úteis

```bash
# Verificar logs de um serviço específico
docker-compose logs video-processing-service

# Reiniciar um serviço
docker-compose restart video-upload-api

# Atualizar apenas um serviço
docker-compose up -d --no-deps video-processing-service

# Backup de dados
docker run --rm -v visionary-analytics_video_uploads:/data -v $(pwd):/backup ubuntu tar czf /backup/uploads-backup.tar.gz /data

# Limpeza de containers antigos
docker system prune -f
```

### 2. Monitoramento de Saúde

```bash
# Script de health check
#!/bin/bash
# health-check.sh

echo "Verificando VideoUpload.API..."
curl -f http://localhost:5001/swagger || echo "VideoUpload.API não está respondendo"

echo "Verificando ResultQuery.API..."
curl -f http://localhost:5002/swagger || echo "ResultQuery.API não está respondendo"

echo "Verificando RabbitMQ..."
curl -f http://localhost:15672 || echo "RabbitMQ Management não está respondendo"
```

### 3. Backup e Recuperação

```bash
# Backup completo
docker-compose down
tar czf backup-$(date +%Y%m%d).tar.gz .

# Recuperação
tar xzf backup-20250927.tar.gz
docker-compose up -d
```

## Troubleshooting

### Problemas Comuns

#### 1. Erro de Conexão com RabbitMQ
```bash
# Verificar se RabbitMQ está rodando
docker-compose ps rabbitmq

# Verificar logs do RabbitMQ
docker-compose logs rabbitmq

# Reiniciar RabbitMQ
docker-compose restart rabbitmq
```

#### 2. Erro de Processamento de Vídeo
```bash
# Verificar se FFmpeg está instalado no container
docker-compose exec video-processing-service ffmpeg -version

# Verificar logs do serviço de processamento
docker-compose logs video-processing-service
```

#### 3. Problemas de Performance
```bash
# Monitorar uso de recursos
docker stats

# Verificar espaço em disco
df -h

# Limpar arquivos temporários
docker-compose exec video-processing-service find /tmp -name "video_frames_*" -type d -exec rm -rf {} +
```

### Logs e Debugging

```bash
# Habilitar logs detalhados
export LOGGING_LEVEL=Debug
docker-compose up -d

# Acessar container para debugging
docker-compose exec video-processing-service bash

# Verificar configurações
docker-compose config
```

## Escalabilidade

### Escalando Horizontalmente

```yaml
# docker-compose.scale.yml
version: '3.8'

services:
  video-processing-service:
    deploy:
      replicas: 3
    environment:
      - DOTNET_ENVIRONMENT=Production
      - INSTANCE_ID=${HOSTNAME}
```

```bash
# Executar múltiplas instâncias
docker-compose -f docker-compose.yml -f docker-compose.scale.yml up -d --scale video-processing-service=3
```

### Load Balancer (HAProxy exemplo)

```
# haproxy.cfg
global
    daemon

defaults
    mode http
    timeout connect 5000ms
    timeout client 50000ms
    timeout server 50000ms

frontend api_frontend
    bind *:80
    acl is_upload path_beg /api/videoupload
    acl is_query path_beg /api/result
    
    use_backend upload_backend if is_upload
    use_backend query_backend if is_query

backend upload_backend
    balance roundrobin
    server upload1 localhost:5001 check

backend query_backend
    balance roundrobin
    server query1 localhost:5002 check
```

## Segurança

### Configurações de Segurança Recomendadas

1. **Firewall**: Bloquear portas desnecessárias
2. **SSL/TLS**: Usar certificados válidos
3. **Autenticação**: Implementar autenticação nas APIs
4. **Rate Limiting**: Limitar requisições por IP
5. **Validação**: Validar rigorosamente uploads

### Exemplo de Configuração de Firewall

```bash
# UFW (Ubuntu)
sudo ufw allow 22/tcp
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp
sudo ufw deny 5672/tcp
sudo ufw deny 15672/tcp
sudo ufw enable
```

Este guia fornece instruções completas para deployment do sistema em diferentes ambientes, desde desenvolvimento local até produção escalável.

