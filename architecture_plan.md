# Plano de Arquitetura e Estrutura do Projeto

## 1. Visão Geral

Este documento detalha o plano de arquitetura e a estrutura do projeto para o microsserviço de decodificação e análise primária de vídeos, conforme os requisitos do Hackathon 7NETT. O objetivo principal é desenvolver uma solução de alta performance, escalável e desacoplada, utilizando as melhores práticas de desenvolvimento em .NET 8.

## 2. Microsserviços Propostos

Para atender aos requisitos funcionais e técnicos, a solução será dividida em três microsserviços principais:

### 2.1. API de Upload de Vídeo (VideoUpload.API)

Este microsserviço será responsável por receber os arquivos de vídeo enviados pelos usuários. Ele atuará como a porta de entrada para o sistema, validando os uploads e enfileirando-os para processamento assíncrono. A comunicação com a fila de processamento será feita através de um sistema de mensageria.

### 2.2. Serviço de Processamento de Vídeo (VideoProcessing.Service)

Este microsserviço consumirá as mensagens da fila, decodificará os vídeos, extrairá frames e identificará QR Codes. Ele será o componente central para a lógica de negócios de análise de vídeo. Os resultados do processamento serão armazenados e disponibilizados para consulta.

### 2.3. API de Consulta de Resultados (ResultQuery.API)

Este microsserviço fornecerá endpoints para que os usuários possam consultar o status do processamento de um vídeo e, após a conclusão, recuperar os resultados detalhados, incluindo os conteúdos dos QR Codes e seus respectivos timestamps.

## 3. Tecnologias Escolhidas

As seguintes tecnologias foram selecionadas para o desenvolvimento do projeto, considerando os requisitos técnicos obrigatórios e as melhores práticas:

### 3.1. Framework Principal: .NET 8

Todos os microsserviços serão desenvolvidos utilizando o .NET 8, aproveitando suas melhorias de performance, recursos de concorrência e o ecossistema robusto para desenvolvimento de aplicações distribuídas.

### 3.2. Processamento de Vídeo: FFMpegCore

Para a manipulação e extração de frames de vídeo, será utilizada a biblioteca `FFMpegCore`. Esta biblioteca é um wrapper .NET para o FFmpeg, amplamente reconhecido por sua eficiência e capacidade de lidar com diversos formatos de vídeo. Sua escolha se alinha com o requisito de utilizar uma biblioteca .NET para processamento de vídeo.

### 3.3. Mensageria: RabbitMQ

Para a fila de processamento assíncrono e a comunicação entre os microsserviços, será implementado o RabbitMQ. Ele é um broker de mensagens robusto e flexível, ideal para cenários de alta demanda e processamento distribuído, atendendo ao requisito de implementação de mensageria.

### 3.4. Containerização: Docker

Todos os microsserviços serão containerizados utilizando Docker. Isso garantirá portabilidade, isolamento e facilidade de implantação em diferentes ambientes, cumprindo o requisito de containerização.

### 3.5. Armazenamento de Dados: (A definir - Inicialmente em memória ou arquivo simples para MVP)

Para o MVP, os resultados do processamento e o status dos vídeos serão armazenados em memória ou em arquivos temporários para simplificar a implementação inicial. Em fases futuras, um banco de dados NoSQL (como MongoDB ou Redis, conforme requisitos opcionais) poderá ser integrado para persistência de dados em larga escala.

## 4. Estrutura do Projeto

O projeto será organizado em uma solução .NET com múltiplos projetos, cada um representando um microsserviço ou uma camada compartilhada. A estrutura de pastas será a seguinte:

```
├── src/
│   ├── VideoUpload.API/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── VideoProcessing.Service/
│   │   ├── Handlers/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── ResultQuery.API/
│   │   ├── Controllers/
│   │   ├── Models/
│   │   ├── Services/
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── Shared.Models/
│   │   └── VideoProcessingRequest.cs
│   │   └── VideoProcessingResult.cs
│   └── Solution.sln
├── docker-compose.yml
├── README.md
└── architecture_plan.md
```

### 4.1. Shared.Models

Este projeto conterá modelos de dados compartilhados entre os microsserviços, como a estrutura da mensagem de requisição de processamento de vídeo e o formato dos resultados. Isso garantirá consistência e evitará duplicação de código.

## 5. Fluxo de Processamento

1.  **Upload de Vídeo**: O usuário envia um vídeo para a `VideoUpload.API`.
2.  **Enfileiramento**: A `VideoUpload.API` valida o vídeo e publica uma mensagem contendo os detalhes do vídeo (ex: caminho do arquivo, ID único) em uma fila do RabbitMQ.
3.  **Consumo e Processamento**: O `VideoProcessing.Service` consome a mensagem da fila, baixa o vídeo, utiliza `FFMpegCore` para extrair frames e identificar QR Codes. Os resultados são armazenados internamente.
4.  **Notificação de Conclusão**: Após o processamento, o `VideoProcessing.Service` atualiza o status do vídeo e, opcionalmente, publica uma mensagem de conclusão em outra fila ou tópico do RabbitMQ.
5.  **Consulta de Status/Resultados**: A `ResultQuery.API` expõe endpoints para que o usuário possa consultar o status atual do processamento de um vídeo e, quando concluído, recuperar os resultados detalhados.

## 6. Próximos Passos

Com este plano de arquitetura e estrutura definidos, os próximos passos incluem a configuração do ambiente de desenvolvimento, a criação dos projetos .NET e a implementação gradual de cada microsserviço.

