# Documentação das APIs - Sistema de Análise de Vídeo

## Visão Geral

O sistema expõe duas APIs REST principais para interação com o sistema de análise de vídeo:

1. **VideoUpload.API** (Porta 5001) - Gerenciamento de uploads de vídeo
2. **ResultQuery.API** (Porta 5002) - Consulta de status e resultados

Todas as APIs seguem padrões REST e retornam dados em formato JSON.

## VideoUpload.API

### Base URL
```
http://localhost:5001/api
```

### Endpoints

#### POST /videoupload/upload

Realiza upload de um arquivo de vídeo para processamento.

**Parâmetros:**
- `videoFile` (form-data, obrigatório): Arquivo de vídeo (.mp4 ou .avi)

**Headers:**
```
Content-Type: multipart/form-data
```

**Exemplo de Requisição:**
```bash
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -H "Content-Type: multipart/form-data" \
  -F "videoFile=@exemplo.mp4"
```

**Resposta de Sucesso (200 OK):**
```json
{
  "videoId": "123e4567-e89b-12d3-a456-426614174000",
  "status": "Queued",
  "message": "Video uploaded and queued for processing."
}
```

**Respostas de Erro:**

**400 Bad Request - Nenhum arquivo enviado:**
```json
{
  "error": "No file uploaded."
}
```

**400 Bad Request - Formato inválido:**
```json
{
  "error": "Only .mp4 and .avi files are allowed."
}
```

**500 Internal Server Error:**
```json
{
  "error": "Internal server error occurred while uploading video."
}
```

### Validações

- **Formatos aceitos**: .mp4, .avi
- **Tamanho máximo**: Configurável (padrão: 500MB)
- **Tipos MIME aceitos**: video/mp4, video/x-msvideo

## ResultQuery.API

### Base URL
```
http://localhost:5002/api
```

### Endpoints

#### GET /result/status/{videoId}

Consulta o status atual do processamento de um vídeo.

**Parâmetros:**
- `videoId` (path, obrigatório): UUID do vídeo

**Exemplo de Requisição:**
```bash
curl "http://localhost:5002/api/result/status/123e4567-e89b-12d3-a456-426614174000"
```

**Resposta de Sucesso (200 OK):**
```json
{
  "videoId": "123e4567-e89b-12d3-a456-426614174000",
  "status": "Processing",
  "message": "Video is currently being processed"
}
```

**Status Possíveis:**
- `Queued`: Vídeo na fila aguardando processamento
- `Processing`: Vídeo sendo processado atualmente
- `Completed`: Processamento concluído com sucesso
- `Failed`: Processamento falhou

#### GET /result/result/{videoId}

Obtém os resultados completos do processamento de um vídeo.

**Parâmetros:**
- `videoId` (path, obrigatório): UUID do vídeo

**Exemplo de Requisição:**
```bash
curl "http://localhost:5002/api/result/result/123e4567-e89b-12d3-a456-426614174000"
```

**Resposta de Sucesso (200 OK):**
```json
{
  "videoId": "123e4567-e89b-12d3-a456-426614174000",
  "status": "Completed",
  "processedAt": "2025-09-27T10:30:00Z",
  "qrCodesFound": 3,
  "qrCodes": [
    {
      "content": "https://example.com/qr1",
      "timestampSeconds": 15.5,
      "frameNumber": 15
    },
    {
      "content": "Product ID: ABC123",
      "timestampSeconds": 45.2,
      "frameNumber": 45
    },
    {
      "content": "Contact: +55 11 99999-9999",
      "timestampSeconds": 78.8,
      "frameNumber": 78
    }
  ]
}
```

**Respostas de Erro:**

**404 Not Found - Vídeo não encontrado:**
```json
{
  "error": "No result found for video 123e4567-e89b-12d3-a456-426614174000"
}
```

**400 Bad Request - Processamento não concluído:**
```json
{
  "videoId": "123e4567-e89b-12d3-a456-426614174000",
  "status": "Processing",
  "message": "Video processing is not yet completed. Please check status first.",
  "errorMessage": null
}
```

**400 Bad Request - Processamento falhou:**
```json
{
  "videoId": "123e4567-e89b-12d3-a456-426614174000",
  "status": "Failed",
  "message": "Video processing is not yet completed. Please check status first.",
  "errorMessage": "FFmpeg error: Invalid video format"
}
```

## Modelos de Dados

### VideoProcessingRequest
```json
{
  "id": "uuid",
  "fileName": "string",
  "filePath": "string",
  "uploadedAt": "datetime",
  "status": "ProcessingStatus"
}
```

### VideoProcessingResult
```json
{
  "videoId": "uuid",
  "status": "ProcessingStatus",
  "processedAt": "datetime",
  "qrCodes": ["QrCodeResult"],
  "errorMessage": "string|null"
}
```

### QrCodeResult
```json
{
  "content": "string",
  "timestampSeconds": "double",
  "frameNumber": "integer"
}
```

### ProcessingStatus (Enum)
- `Queued` (0)
- `Processing` (1)
- `Completed` (2)
- `Failed` (3)

## Códigos de Status HTTP

### Códigos de Sucesso
- **200 OK**: Requisição processada com sucesso
- **201 Created**: Recurso criado com sucesso (upload)

### Códigos de Erro do Cliente
- **400 Bad Request**: Dados inválidos na requisição
- **404 Not Found**: Recurso não encontrado
- **413 Payload Too Large**: Arquivo muito grande
- **415 Unsupported Media Type**: Formato de arquivo não suportado

### Códigos de Erro do Servidor
- **500 Internal Server Error**: Erro interno do servidor
- **503 Service Unavailable**: Serviço temporariamente indisponível

## Exemplos de Uso Completo

### Fluxo Completo de Processamento

#### 1. Upload do Vídeo
```bash
# Upload
response=$(curl -s -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@video_com_qrcodes.mp4")

# Extrair videoId da resposta
videoId=$(echo $response | jq -r '.videoId')
echo "Video ID: $videoId"
```

#### 2. Monitoramento do Status
```bash
# Verificar status periodicamente
while true; do
  status=$(curl -s "http://localhost:5002/api/result/status/$videoId" | jq -r '.status')
  echo "Status atual: $status"
  
  if [ "$status" = "Completed" ] || [ "$status" = "Failed" ]; then
    break
  fi
  
  sleep 5
done
```

#### 3. Obtenção dos Resultados
```bash
# Obter resultados finais
if [ "$status" = "Completed" ]; then
  curl -s "http://localhost:5002/api/result/result/$videoId" | jq '.'
else
  echo "Processamento falhou"
fi
```

### Script Python Completo

```python
import requests
import time
import json

def upload_video(file_path):
    """Upload de vídeo e retorna o ID"""
    url = "http://localhost:5001/api/videoupload/upload"
    
    with open(file_path, 'rb') as f:
        files = {'videoFile': f}
        response = requests.post(url, files=files)
    
    if response.status_code == 200:
        return response.json()['videoId']
    else:
        raise Exception(f"Upload falhou: {response.text}")

def check_status(video_id):
    """Verifica status do processamento"""
    url = f"http://localhost:5002/api/result/status/{video_id}"
    response = requests.get(url)
    
    if response.status_code == 200:
        return response.json()['status']
    else:
        raise Exception(f"Erro ao verificar status: {response.text}")

def get_results(video_id):
    """Obtém resultados do processamento"""
    url = f"http://localhost:5002/api/result/result/{video_id}"
    response = requests.get(url)
    
    if response.status_code == 200:
        return response.json()
    else:
        raise Exception(f"Erro ao obter resultados: {response.text}")

# Exemplo de uso
if __name__ == "__main__":
    # Upload
    video_id = upload_video("exemplo.mp4")
    print(f"Vídeo enviado com ID: {video_id}")
    
    # Monitoramento
    while True:
        status = check_status(video_id)
        print(f"Status: {status}")
        
        if status in ['Completed', 'Failed']:
            break
            
        time.sleep(5)
    
    # Resultados
    if status == 'Completed':
        results = get_results(video_id)
        print(f"QR Codes encontrados: {results['qrCodesFound']}")
        
        for qr in results['qrCodes']:
            print(f"- {qr['content']} (em {qr['timestampSeconds']}s)")
    else:
        print("Processamento falhou")
```

## Rate Limiting e Throttling

### Limites Atuais
- **Upload**: 10 uploads por minuto por IP
- **Consultas**: 100 requisições por minuto por IP

### Headers de Rate Limiting
```
X-RateLimit-Limit: 10
X-RateLimit-Remaining: 7
X-RateLimit-Reset: 1695811200
```

## Versionamento da API

Atualmente na versão 1.0. Futuras versões serão versionadas através de:
- Headers: `API-Version: 1.0`
- URL: `/api/v1/videoupload/upload`

## Swagger/OpenAPI

Documentação interativa disponível em:
- VideoUpload.API: http://localhost:5001/swagger
- ResultQuery.API: http://localhost:5002/swagger

## Suporte e Contato

Para questões técnicas ou suporte, consulte:
- Documentação completa no repositório
- Issues no GitHub
- Logs detalhados nos containers Docker

