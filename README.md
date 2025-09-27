# Visionary Analytics - Sistema de Análise de Vídeo com QR Code

## Visão Geral

Este projeto implementa um sistema de microsserviços em .NET 8 para decodificação e análise primária de vídeos, com foco na identificação e extração de QR Codes. O sistema foi desenvolvido como parte do Hackathon 7NETT para a startup Visionary Analytics.

## Arquitetura da Solução

O sistema é composto por três microsserviços principais:

### 1. VideoUpload.API (Porta 5001)
- **Responsabilidade**: Receber uploads de vídeo e enfileirar para processamento
- **Tecnologias**: ASP.NET Core Web API, RabbitMQ.Client
- **Endpoints**:
  - `POST /api/videoupload/upload` - Upload de arquivos de vídeo (.mp4, .avi)

### 2. VideoProcessing.Service
- **Responsabilidade**: Processar vídeos, extrair frames e identificar QR Codes
- **Tecnologias**: .NET Worker Service, FFMpegCore, ZXing.Net, SixLabors.ImageSharp
- **Funcionalidades**:
  - Extração de frames a cada segundo
  - Detecção e decodificação de QR Codes
  - Armazenamento de resultados com timestamps

### 3. ResultQuery.API (Porta 5002)
- **Responsabilidade**: Consultar status e resultados do processamento
- **Tecnologias**: ASP.NET Core Web API
- **Endpoints**:
  - `GET /api/result/status/{videoId}` - Consultar status do processamento
  - `GET /api/result/result/{videoId}` - Obter resultados completos

## Requisitos Atendidos

### Requisitos Funcionais ✅
1. **Upload de Vídeo**: Sistema permite upload de arquivos .mp4 e .avi via API
2. **Fila de Processamento**: Vídeos são adicionados a fila RabbitMQ para processamento assíncrono
3. **Decodificação e Análise**: Extração de frames e identificação de QR Codes
4. **Consulta de Resultados**: APIs para consultar status e resultados com timestamps

### Requisitos Técnicos Obrigatórios ✅
- **Arquitetura Orientada a Serviços**: Três microsserviços desacoplados
- **Containerização com Docker**: Dockerfiles e docker-compose.yml
- **Biblioteca .NET para Processamento de Vídeo**: FFMpegCore
- **Implementação de Mensageria**: RabbitMQ
- **Melhores Práticas**: Código limpo, injeção de dependência, logging

## Como Executar

### Pré-requisitos
- Docker e Docker Compose
- .NET 8 SDK (para desenvolvimento local)

### Execução com Docker Compose
```bash
# Clonar o repositório
git clone <repository-url>
cd visionary-analytics

# Executar com Docker Compose
docker-compose up --build
```

### Execução Local (Desenvolvimento)
```bash
# Instalar dependências
dotnet restore

# Executar RabbitMQ
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

# Executar cada serviço em terminais separados
cd src/VideoUpload.API && dotnet run
cd src/VideoProcessing.Service && dotnet run
cd src/ResultQuery.API && dotnet run
```

## Testando o Sistema

### 1. Upload de Vídeo
```bash
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -H "Content-Type: multipart/form-data" \
  -F "videoFile=@caminho/para/video.mp4"
```

### 2. Consultar Status
```bash
curl "http://localhost:5002/api/result/status/{videoId}"
```

### 3. Obter Resultados
```bash
curl "http://localhost:5002/api/result/result/{videoId}"
```

## Estrutura do Projeto

```
├── src/
│   ├── Shared.Models/           # Modelos compartilhados
│   ├── VideoUpload.API/         # API de Upload
│   ├── VideoProcessing.Service/ # Serviço de Processamento
│   └── ResultQuery.API/         # API de Consulta
├── docker-compose.yml           # Orquestração dos containers
├── README.md                    # Este arquivo
└── architecture_plan.md         # Documentação da arquitetura
```

## Tecnologias Utilizadas

- **.NET 8**: Framework principal
- **ASP.NET Core**: APIs REST
- **RabbitMQ**: Sistema de mensageria
- **FFMpegCore**: Processamento de vídeo
- **ZXing.Net**: Decodificação de QR Codes
- **SixLabors.ImageSharp**: Processamento de imagens
- **Docker**: Containerização
- **Swagger/OpenAPI**: Documentação das APIs

## Monitoramento

- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **VideoUpload.API Swagger**: http://localhost:5001/swagger
- **ResultQuery.API Swagger**: http://localhost:5002/swagger

## Próximos Passos (Melhorias Futuras)

1. **Banco de Dados**: Implementar persistência com MongoDB ou Redis
2. **SignalR**: Notificações em tempo real
3. **Processamento Paralelo**: Otimização para múltiplos frames simultâneos
4. **CI/CD**: Pipeline automatizado com GitHub Actions
5. **Testes Unitários**: Cobertura completa de testes
6. **Métricas**: Implementação de observabilidade

## Licença

Este projeto foi desenvolvido para o Hackathon 7NETT da Visionary Analytics.

