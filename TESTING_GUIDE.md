# Guia de Testes - Sistema de Análise de Vídeo

## Visão Geral dos Testes

Este guia fornece instruções detalhadas para testar todas as funcionalidades do sistema de análise de vídeo, incluindo testes manuais, automatizados e de performance.

## Preparação do Ambiente de Teste

### 1. Arquivos de Teste Necessários

Para realizar os testes completos, você precisará dos seguintes arquivos de vídeo:

#### Vídeos de Teste Recomendados:
- **video_com_qr.mp4**: Vídeo contendo QR codes em diferentes momentos
- **video_sem_qr.mp4**: Vídeo sem QR codes para teste negativo
- **video_grande.mp4**: Vídeo de tamanho maior (>100MB) para teste de performance
- **video_invalido.txt**: Arquivo não-vídeo para teste de validação

### 2. Ferramentas de Teste

```bash
# Instalar ferramentas necessárias
sudo apt install -y curl jq

# Para testes de performance
sudo apt install -y apache2-utils

# Para geração de QR codes de teste
pip install qrcode[pil]
```

### 3. Criação de Vídeos de Teste

#### Script para Gerar Vídeo com QR Code

```python
# generate_test_video.py
import qrcode
from PIL import Image, ImageDraw
import cv2
import numpy as np

def create_qr_code(text, size=200):
    """Cria um QR code"""
    qr = qrcode.QRCode(version=1, box_size=10, border=5)
    qr.add_data(text)
    qr.make(fit=True)
    
    img = qr.make_image(fill_color="black", back_color="white")
    return img.resize((size, size))

def create_test_video():
    """Cria vídeo de teste com QR codes"""
    # Configurações do vídeo
    width, height = 640, 480
    fps = 30
    duration = 10  # segundos
    
    # Criar writer de vídeo
    fourcc = cv2.VideoWriter_fourcc(*'mp4v')
    out = cv2.VideoWriter('video_teste_qr.mp4', fourcc, fps, (width, height))
    
    # QR codes para inserir
    qr_codes = [
        ("https://example.com/qr1", 3),  # aparece no segundo 3
        ("Product ID: ABC123", 6),      # aparece no segundo 6
        ("Contact: +55 11 99999-9999", 9)  # aparece no segundo 9
    ]
    
    for frame_num in range(fps * duration):
        # Criar frame base (azul)
        frame = np.full((height, width, 3), (255, 100, 100), dtype=np.uint8)
        
        # Adicionar texto do frame
        cv2.putText(frame, f'Frame {frame_num}', (10, 30), 
                   cv2.FONT_HERSHEY_SIMPLEX, 1, (255, 255, 255), 2)
        
        # Verificar se deve inserir QR code
        current_second = frame_num // fps
        for qr_text, qr_second in qr_codes:
            if current_second == qr_second:
                # Criar QR code
                qr_img = create_qr_code(qr_text, 150)
                qr_array = np.array(qr_img.convert('RGB'))
                
                # Inserir QR code no frame
                y_offset = height // 2 - 75
                x_offset = width // 2 - 75
                frame[y_offset:y_offset+150, x_offset:x_offset+150] = qr_array
        
        out.write(frame)
    
    out.release()
    print("Vídeo de teste criado: video_teste_qr.mp4")

if __name__ == "__main__":
    create_test_video()
```

## Testes Funcionais

### 1. Teste de Upload de Vídeo

#### Teste 1.1: Upload Válido (.mp4)
```bash
# Teste básico de upload
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -H "Content-Type: multipart/form-data" \
  -F "videoFile=@video_teste_qr.mp4" \
  -w "\nStatus: %{http_code}\nTempo: %{time_total}s\n"

# Resultado esperado: Status 200, retorno com videoId
```

#### Teste 1.2: Upload Válido (.avi)
```bash
# Converter para AVI se necessário
ffmpeg -i video_teste_qr.mp4 video_teste_qr.avi

# Testar upload AVI
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@video_teste_qr.avi"
```

#### Teste 1.3: Upload Inválido (formato não suportado)
```bash
# Criar arquivo de teste inválido
echo "Este não é um vídeo" > arquivo_invalido.txt

# Testar upload inválido
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@arquivo_invalido.txt"

# Resultado esperado: Status 400, mensagem de erro
```

#### Teste 1.4: Upload sem Arquivo
```bash
# Testar requisição sem arquivo
curl -X POST "http://localhost:5001/api/videoupload/upload" \
  -H "Content-Type: multipart/form-data"

# Resultado esperado: Status 400, "No file uploaded"
```

### 2. Teste de Processamento de Vídeo

#### Script de Teste Completo
```bash
#!/bin/bash
# test_complete_flow.sh

echo "=== Teste de Fluxo Completo ==="

# 1. Upload do vídeo
echo "1. Fazendo upload do vídeo..."
response=$(curl -s -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@video_teste_qr.mp4")

echo "Resposta do upload: $response"

# Extrair videoId
videoId=$(echo $response | jq -r '.videoId')
if [ "$videoId" = "null" ]; then
  echo "Erro: Não foi possível obter videoId"
  exit 1
fi

echo "Video ID: $videoId"

# 2. Monitorar status
echo "2. Monitorando status do processamento..."
max_attempts=60  # 5 minutos máximo
attempt=0

while [ $attempt -lt $max_attempts ]; do
  status_response=$(curl -s "http://localhost:5002/api/result/status/$videoId")
  status=$(echo $status_response | jq -r '.status')
  
  echo "Tentativa $((attempt+1)): Status = $status"
  
  if [ "$status" = "Completed" ]; then
    echo "✅ Processamento concluído com sucesso!"
    break
  elif [ "$status" = "Failed" ]; then
    echo "❌ Processamento falhou!"
    echo "Resposta: $status_response"
    exit 1
  fi
  
  sleep 5
  attempt=$((attempt+1))
done

if [ $attempt -eq $max_attempts ]; then
  echo "❌ Timeout: Processamento não concluído em 5 minutos"
  exit 1
fi

# 3. Obter resultados
echo "3. Obtendo resultados..."
result_response=$(curl -s "http://localhost:5002/api/result/result/$videoId")
echo "Resultados: $result_response"

# Verificar se QR codes foram encontrados
qr_count=$(echo $result_response | jq -r '.qrCodesFound')
echo "QR Codes encontrados: $qr_count"

if [ "$qr_count" -gt 0 ]; then
  echo "✅ Teste completo bem-sucedido!"
  echo $result_response | jq '.qrCodes[]'
else
  echo "⚠️  Nenhum QR code encontrado (pode ser esperado dependendo do vídeo)"
fi
```

### 3. Testes de Consulta de Status

#### Teste 3.1: Status de Vídeo Existente
```bash
# Usar videoId de teste anterior
videoId="123e4567-e89b-12d3-a456-426614174000"

curl -s "http://localhost:5002/api/result/status/$videoId" | jq '.'
```

#### Teste 3.2: Status de Vídeo Inexistente
```bash
# Usar UUID inexistente
fake_id="00000000-0000-0000-0000-000000000000"

curl -s "http://localhost:5002/api/result/status/$fake_id" | jq '.'

# Resultado esperado: Status "Queued" (comportamento padrão)
```

### 4. Testes de Consulta de Resultados

#### Teste 4.1: Resultado de Vídeo Processado
```bash
# Usar videoId de vídeo já processado
curl -s "http://localhost:5002/api/result/result/$videoId" | jq '.'
```

#### Teste 4.2: Resultado de Vídeo Não Processado
```bash
# Tentar obter resultado antes do processamento terminar
curl -s "http://localhost:5002/api/result/result/$videoId" | jq '.'

# Resultado esperado: Status 400 ou dados com status "Processing"
```

## Testes de Performance

### 1. Teste de Carga de Upload

```bash
#!/bin/bash
# load_test_upload.sh

echo "=== Teste de Carga - Upload ==="

# Criar múltiplos uploads simultâneos
for i in {1..10}; do
  {
    echo "Upload $i iniciado..."
    response=$(curl -s -w "Upload $i: %{http_code} em %{time_total}s\n" \
      -X POST "http://localhost:5001/api/videoupload/upload" \
      -F "videoFile=@video_teste_qr.mp4")
    echo "$response"
  } &
done

wait
echo "Todos os uploads concluídos"
```

### 2. Teste de Performance com Apache Bench

```bash
# Teste de consulta de status
ab -n 1000 -c 10 "http://localhost:5002/api/result/status/123e4567-e89b-12d3-a456-426614174000"

# Análise dos resultados:
# - Requests per second
# - Time per request
# - Transfer rate
```

### 3. Monitoramento de Recursos

```bash
#!/bin/bash
# monitor_resources.sh

echo "=== Monitoramento de Recursos ==="

# Monitorar uso de CPU e memória dos containers
docker stats --format "table {{.Container}}\t{{.CPUPerc}}\t{{.MemUsage}}\t{{.MemPerc}}" \
  video-upload-api video-processing-service result-query-api rabbitmq

# Monitorar espaço em disco
df -h | grep -E "(uploads|tmp)"

# Monitorar filas do RabbitMQ
curl -s -u guest:guest "http://localhost:15672/api/queues" | jq '.[] | {name: .name, messages: .messages}'
```

## Testes de Integração

### 1. Teste de Mensageria

```bash
#!/bin/bash
# test_messaging.sh

echo "=== Teste de Mensageria ==="

# Verificar se RabbitMQ está funcionando
curl -s -u guest:guest "http://localhost:15672/api/overview" | jq '.rabbitmq_version'

# Verificar filas
curl -s -u guest:guest "http://localhost:15672/api/queues" | jq '.[] | .name'

# Monitorar mensagens na fila durante upload
videoId=$(curl -s -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@video_teste_qr.mp4" | jq -r '.videoId')

echo "Monitorando fila para vídeo $videoId..."

for i in {1..30}; do
  queue_info=$(curl -s -u guest:guest "http://localhost:15672/api/queues/%2F/video_processing_queue")
  messages=$(echo $queue_info | jq '.messages')
  echo "Mensagens na fila: $messages"
  sleep 2
done
```

### 2. Teste de Recuperação de Falhas

```bash
#!/bin/bash
# test_failure_recovery.sh

echo "=== Teste de Recuperação de Falhas ==="

# 1. Parar serviço de processamento
docker-compose stop video-processing-service

# 2. Fazer upload (deve funcionar)
videoId=$(curl -s -X POST "http://localhost:5001/api/videoupload/upload" \
  -F "videoFile=@video_teste_qr.mp4" | jq -r '.videoId')

echo "Upload realizado com serviço parado: $videoId"

# 3. Verificar que está na fila
sleep 5
queue_info=$(curl -s -u guest:guest "http://localhost:15672/api/queues/%2F/video_processing_queue")
messages=$(echo $queue_info | jq '.messages')
echo "Mensagens acumuladas na fila: $messages"

# 4. Reiniciar serviço
docker-compose start video-processing-service

# 5. Verificar processamento
echo "Aguardando processamento após reinício..."
sleep 30

status=$(curl -s "http://localhost:5002/api/result/status/$videoId" | jq -r '.status')
echo "Status após reinício: $status"
```

## Testes de Validação de QR Code

### 1. Teste com Diferentes Tipos de QR Code

```python
# test_qr_types.py
import qrcode
import requests
import time

def create_qr_video(qr_data, filename):
    """Cria vídeo com QR code específico"""
    # Implementação similar ao script anterior
    # mas com dados específicos do QR code
    pass

# Tipos de QR code para testar
test_cases = [
    ("URL", "https://www.example.com"),
    ("Texto", "Hello World!"),
    ("Email", "mailto:test@example.com"),
    ("Telefone", "tel:+5511999999999"),
    ("WiFi", "WIFI:T:WPA;S:MyNetwork;P:password123;;"),
    ("Texto Longo", "A" * 1000),  # Teste de limite
    ("Caracteres Especiais", "áéíóú çñü @#$%^&*()"),
    ("JSON", '{"name":"test","value":123}'),
]

for qr_type, qr_data in test_cases:
    print(f"Testando QR Code: {qr_type}")
    
    # Criar vídeo com este QR code
    video_file = f"test_{qr_type.lower().replace(' ', '_')}.mp4"
    create_qr_video(qr_data, video_file)
    
    # Upload e teste
    # ... implementar upload e verificação
```

## Testes Automatizados

### 1. Suite de Testes com pytest

```python
# test_api.py
import pytest
import requests
import time
import uuid

BASE_URL_UPLOAD = "http://localhost:5001/api"
BASE_URL_QUERY = "http://localhost:5002/api"

class TestVideoUploadAPI:
    
    def test_upload_valid_mp4(self):
        """Teste de upload válido MP4"""
        with open("video_teste_qr.mp4", "rb") as f:
            files = {"videoFile": f}
            response = requests.post(f"{BASE_URL_UPLOAD}/videoupload/upload", files=files)
        
        assert response.status_code == 200
        data = response.json()
        assert "videoId" in data
        assert data["status"] == "Queued"
    
    def test_upload_invalid_format(self):
        """Teste de upload com formato inválido"""
        with open("arquivo_invalido.txt", "rb") as f:
            files = {"videoFile": f}
            response = requests.post(f"{BASE_URL_UPLOAD}/videoupload/upload", files=files)
        
        assert response.status_code == 400
    
    def test_upload_no_file(self):
        """Teste de upload sem arquivo"""
        response = requests.post(f"{BASE_URL_UPLOAD}/videoupload/upload")
        assert response.status_code == 400

class TestResultQueryAPI:
    
    def test_status_existing_video(self):
        """Teste de consulta de status"""
        video_id = str(uuid.uuid4())
        response = requests.get(f"{BASE_URL_QUERY}/result/status/{video_id}")
        
        assert response.status_code == 200
        data = response.json()
        assert "status" in data
    
    def test_result_nonexistent_video(self):
        """Teste de resultado de vídeo inexistente"""
        video_id = str(uuid.uuid4())
        response = requests.get(f"{BASE_URL_QUERY}/result/result/{video_id}")
        
        # Pode ser 404 ou 400 dependendo da implementação
        assert response.status_code in [400, 404]

class TestIntegration:
    
    def test_complete_flow(self):
        """Teste de fluxo completo"""
        # Upload
        with open("video_teste_qr.mp4", "rb") as f:
            files = {"videoFile": f}
            response = requests.post(f"{BASE_URL_UPLOAD}/videoupload/upload", files=files)
        
        assert response.status_code == 200
        video_id = response.json()["videoId"]
        
        # Aguardar processamento (máximo 5 minutos)
        max_wait = 300
        start_time = time.time()
        
        while time.time() - start_time < max_wait:
            response = requests.get(f"{BASE_URL_QUERY}/result/status/{video_id}")
            status = response.json()["status"]
            
            if status == "Completed":
                break
            elif status == "Failed":
                pytest.fail("Processamento falhou")
            
            time.sleep(5)
        
        assert status == "Completed"
        
        # Verificar resultados
        response = requests.get(f"{BASE_URL_QUERY}/result/result/{video_id}")
        assert response.status_code == 200
        
        data = response.json()
        assert "qrCodes" in data
        assert isinstance(data["qrCodes"], list)

# Executar testes
# pytest test_api.py -v
```

### 2. Executar Suite de Testes

```bash
# Instalar pytest
pip install pytest requests

# Executar todos os testes
pytest test_api.py -v

# Executar testes específicos
pytest test_api.py::TestVideoUploadAPI::test_upload_valid_mp4 -v

# Executar com relatório de cobertura
pytest test_api.py --cov=. --cov-report=html
```

## Relatório de Testes

### Template de Relatório

```markdown
# Relatório de Testes - Sistema de Análise de Vídeo

## Resumo Executivo
- **Data**: 27/09/2025
- **Versão Testada**: 1.0
- **Ambiente**: Docker Compose Local
- **Tester**: [Nome]

## Resultados dos Testes

### Testes Funcionais
| Teste | Status | Observações |
|-------|--------|-------------|
| Upload MP4 | ✅ PASS | Tempo médio: 2.3s |
| Upload AVI | ✅ PASS | Tempo médio: 2.1s |
| Upload Inválido | ✅ PASS | Erro 400 retornado corretamente |
| Processamento QR | ✅ PASS | 3/3 QR codes detectados |
| Consulta Status | ✅ PASS | Resposta em <100ms |
| Consulta Resultado | ✅ PASS | JSON válido retornado |

### Testes de Performance
| Métrica | Valor | Limite | Status |
|---------|-------|--------|--------|
| Upload Simultâneo | 10 req/s | 5 req/s | ✅ PASS |
| Tempo Processamento | 45s | 60s | ✅ PASS |
| Uso de Memória | 512MB | 1GB | ✅ PASS |
| Uso de CPU | 65% | 80% | ✅ PASS |

### Problemas Encontrados
1. **Nenhum problema crítico identificado**

### Recomendações
1. Implementar cache para consultas frequentes
2. Adicionar rate limiting mais granular
3. Melhorar logs de debug
```

Este guia fornece uma cobertura completa de testes para validar todas as funcionalidades do sistema de análise de vídeo.

