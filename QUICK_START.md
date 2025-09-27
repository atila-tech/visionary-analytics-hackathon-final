# Guia de Início Rápido - Sistema de Análise de Vídeo

## 🚀 Execução Rápida (5 minutos)

### Pré-requisitos
- Docker e Docker Compose instalados
- Pelo menos 8GB de RAM disponível
- Portas 5001, 5002, 5672, 15672 livres

### 1. Extrair e Executar
```bash
# Extrair o projeto
unzip visionary-analytics-hackathon.zip
cd visionary-analytics-hackathon

# Executar todos os serviços
docker-compose up --build
```

### 2. Verificar se está funcionando
Aguarde cerca de 2-3 minutos para todos os serviços iniciarem, então acesse:

- **VideoUpload.API**: http://localhost:5001/swagger
- **ResultQuery.API**: http://localhost:5002/swagger  
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)

### 3. Testar o Sistema

#### Upload de um vídeo:
```bash
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@seu_video.mp4"
```

#### Consultar status (use o videoId retornado):
```bash
curl "http://localhost:5002/api/result/status/SEU_VIDEO_ID"
```

#### Obter resultados (quando status = "Completed"):
```bash
curl "http://localhost:5002/api/result/result/SEU_VIDEO_ID"
```

## 📋 O que o Sistema Faz

1. **Recebe vídeos** (.mp4 ou .avi) via API REST
2. **Processa assincronamente** usando RabbitMQ
3. **Extrai frames** a cada segundo usando FFmpeg
4. **Detecta QR Codes** em cada frame usando ZXing
5. **Retorna resultados** com conteúdo e timestamps dos QR Codes encontrados

## 🏗️ Arquitetura

- **VideoUpload.API** (porta 5001): Recebe uploads
- **VideoProcessing.Service**: Processa vídeos em background  
- **ResultQuery.API** (porta 5002): Consulta status e resultados
- **RabbitMQ**: Sistema de mensageria entre os serviços

## 📚 Documentação Completa

- `README.md` - Visão geral do projeto
- `ARCHITECTURE.md` - Documentação detalhada da arquitetura
- `API_DOCUMENTATION.md` - Documentação completa das APIs
- `DEPLOYMENT_GUIDE.md` - Guia de deployment para produção
- `TESTING_GUIDE.md` - Guia completo de testes

## 🛠️ Desenvolvimento Local

Para executar sem Docker (desenvolvimento):

```bash
# 1. Instalar .NET 8 SDK
# 2. Executar RabbitMQ
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# 3. Executar cada serviço (terminais separados)
cd src/VideoUpload.API && dotnet run
cd src/VideoProcessing.Service && dotnet run  
cd src/ResultQuery.API && dotnet run
```

## ❓ Problemas Comuns

**Erro de porta ocupada**: Altere as portas no docker-compose.yml

**Erro de memória**: Certifique-se de ter pelo menos 8GB RAM disponível

**Serviços não iniciam**: Execute `docker-compose logs` para ver os erros

## 🎯 Requisitos Atendidos (Hackathon 7NETT)

✅ **Funcionais**:
- Upload de vídeo (.mp4, .avi)
- Fila de processamento assíncrono
- Decodificação e análise de frames
- Identificação de QR Codes
- Consulta de status e resultados

✅ **Técnicos Obrigatórios**:
- Arquitetura orientada a serviços
- Containerização com Docker
- FFMpegCore para processamento de vídeo
- RabbitMQ para mensageria
- Código limpo e boas práticas

## 📞 Suporte

Para dúvidas ou problemas:
1. Consulte a documentação completa
2. Verifique os logs: `docker-compose logs`
3. Acesse o RabbitMQ Management para debug da fila

