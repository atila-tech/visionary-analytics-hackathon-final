# Documentação da Arquitetura - Sistema de Análise de Vídeo

**Autor**: Manus AI  
**Data**: 27 de Setembro de 2025  
**Versão**: 1.0

## 1. Introdução

Este documento apresenta a arquitetura detalhada do sistema de análise de vídeo desenvolvido para a Visionary Analytics. O sistema foi projetado para atender aos requisitos específicos do Hackathon 7NETT, implementando uma solução robusta e escalável para processamento automatizado de vídeos com identificação de QR Codes.

A arquitetura adotada segue os princípios de microsserviços, garantindo desacoplamento, escalabilidade e manutenibilidade. Cada componente foi cuidadosamente projetado para desempenhar uma função específica dentro do ecossistema, permitindo evolução independente e deployment granular.

## 2. Visão Geral da Arquitetura

### 2.1. Padrão Arquitetural

O sistema implementa uma arquitetura orientada a serviços (SOA) baseada em microsserviços, onde cada serviço é responsável por um domínio específico do negócio. Esta abordagem oferece várias vantagens significativas para o contexto da Visionary Analytics.

A separação de responsabilidades permite que diferentes equipes trabalhem independentemente em cada microsserviço, acelerando o desenvolvimento e reduzindo conflitos de integração. Além disso, a arquitetura facilita a escalabilidade horizontal, permitindo que componentes com maior demanda sejam escalados independentemente dos demais.

### 2.2. Componentes Principais

O sistema é composto por três microsserviços principais, cada um executando em seu próprio processo e comunicando-se através de interfaces bem definidas:

**VideoUpload.API** atua como o ponto de entrada do sistema, responsável por receber uploads de vídeo dos usuários e iniciar o fluxo de processamento. Este serviço implementa validações de entrada, gerenciamento de arquivos e publicação de mensagens na fila de processamento.

**VideoProcessing.Service** representa o núcleo do processamento, consumindo mensagens da fila e executando a análise detalhada dos vídeos. Este serviço utiliza bibliotecas especializadas para extração de frames e identificação de QR Codes, implementando algoritmos otimizados para performance.

**ResultQuery.API** fornece interfaces para consulta de status e resultados, permitindo que clientes monitorem o progresso do processamento e recuperem os dados extraídos dos vídeos analisados.

### 2.3. Infraestrutura de Comunicação

A comunicação entre os microsserviços é implementada através de um sistema de mensageria assíncrona utilizando RabbitMQ. Esta abordagem garante desacoplamento temporal entre os serviços, permitindo que o sistema continue operando mesmo quando alguns componentes estão temporariamente indisponíveis.

O RabbitMQ atua como um broker de mensagens confiável, implementando padrões de entrega garantida e recuperação automática em caso de falhas. As filas são configuradas como duráveis, garantindo que mensagens não sejam perdidas mesmo em caso de reinicialização do sistema.

## 3. Detalhamento dos Microsserviços

### 3.1. VideoUpload.API

#### 3.1.1. Responsabilidades

O VideoUpload.API serve como a porta de entrada principal do sistema, implementando funcionalidades críticas para o recebimento e validação de uploads de vídeo. Este serviço é responsável por garantir que apenas arquivos válidos sejam aceitos pelo sistema, implementando validações rigorosas de formato, tamanho e integridade.

O serviço também gerencia o armazenamento temporário dos arquivos de vídeo, organizando-os de forma estruturada no sistema de arquivos e garantindo que cada upload receba um identificador único para rastreamento ao longo do pipeline de processamento.

#### 3.1.2. Tecnologias Utilizadas

A implementação utiliza ASP.NET Core Web API como framework principal, aproveitando suas capacidades nativas para desenvolvimento de APIs REST robustas e performáticas. O framework oferece suporte integrado para validação de modelos, injeção de dependência e middleware customizado.

Para comunicação com o sistema de mensageria, o serviço utiliza a biblioteca RabbitMQ.Client, que fornece uma interface .NET nativa para interação com o RabbitMQ. Esta biblioteca implementa padrões de conexão resilientes e gerenciamento automático de recursos.

#### 3.1.3. Endpoints Implementados

O serviço expõe um endpoint principal para upload de vídeos:

`POST /api/videoupload/upload` - Este endpoint aceita arquivos de vídeo através de multipart/form-data, implementando validações específicas para formatos .mp4 e .avi. O endpoint retorna um identificador único para o vídeo carregado, permitindo rastreamento posterior do processamento.

### 3.2. VideoProcessing.Service

#### 3.2.1. Responsabilidades

O VideoProcessing.Service representa o componente mais complexo do sistema, responsável pela análise detalhada dos vídeos carregados. Este serviço implementa algoritmos sofisticados para extração de frames, processamento de imagens e identificação de códigos QR.

O serviço opera de forma assíncrona, consumindo mensagens da fila de processamento e executando análises que podem durar vários minutos dependendo do tamanho e complexidade do vídeo. Durante o processamento, o serviço mantém informações de status atualizadas, permitindo monitoramento em tempo real do progresso.

#### 3.2.2. Algoritmo de Processamento

O algoritmo de processamento implementa uma abordagem otimizada para análise de vídeos, extraindo frames em intervalos regulares de um segundo. Esta frequência foi escolhida para balancear precisão na detecção de QR Codes com performance de processamento.

Para cada frame extraído, o sistema aplica algoritmos de processamento de imagem para identificar possíveis códigos QR. O processo utiliza a biblioteca ZXing.Net, reconhecida por sua robustez e precisão na decodificação de códigos de barras e QR Codes.

#### 3.2.3. Tecnologias Especializadas

**FFMpegCore** é utilizado como biblioteca principal para manipulação de vídeo, fornecendo uma interface .NET para o poderoso framework FFmpeg. Esta biblioteca permite extração eficiente de frames, análise de metadados de vídeo e conversão entre formatos.

**ZXing.Net** implementa algoritmos avançados para detecção e decodificação de códigos QR, oferecendo configurações flexíveis para otimização de precisão e performance. A biblioteca suporta múltiplos formatos de código de barras e implementa técnicas de correção de erro.

**SixLabors.ImageSharp** fornece capacidades avançadas de processamento de imagem, permitindo manipulação eficiente de pixels, aplicação de filtros e conversão entre formatos de imagem. Esta biblioteca é otimizada para performance e oferece uma API moderna e intuitiva.

### 3.3. ResultQuery.API

#### 3.3.1. Responsabilidades

O ResultQuery.API fornece interfaces para consulta de informações sobre o processamento de vídeos, implementando endpoints otimizados para diferentes tipos de consulta. Este serviço permite que clientes monitorem o progresso do processamento em tempo real e recuperem resultados detalhados após a conclusão da análise.

O serviço implementa padrões de cache inteligente para otimizar performance de consultas frequentes, reduzindo latência e carga no sistema. Além disso, fornece informações estruturadas sobre erros e falhas, facilitando debugging e monitoramento operacional.

#### 3.3.2. Endpoints de Consulta

`GET /api/result/status/{videoId}` - Este endpoint fornece informações em tempo real sobre o status do processamento de um vídeo específico. O retorno inclui estados como "Queued", "Processing", "Completed" ou "Failed", junto com mensagens descritivas.

`GET /api/result/result/{videoId}` - Este endpoint retorna resultados detalhados do processamento, incluindo lista completa de QR Codes encontrados com seus respectivos timestamps e conteúdos decodificados. O endpoint só retorna dados quando o processamento está completo.

## 4. Sistema de Mensageria

### 4.1. Arquitetura do RabbitMQ

O RabbitMQ foi escolhido como sistema de mensageria devido à sua robustez, confiabilidade e amplo suporte na comunidade .NET. O sistema implementa padrões de mensageria assíncrona que garantem desacoplamento temporal entre os microsserviços.

A configuração utiliza filas duráveis para garantir persistência de mensagens mesmo em caso de reinicialização do sistema. Além disso, implementa acknowledgments manuais para garantir que mensagens só sejam removidas da fila após processamento bem-sucedido.

### 4.2. Padrões de Comunicação

O sistema implementa o padrão Producer-Consumer, onde o VideoUpload.API atua como produtor de mensagens e o VideoProcessing.Service como consumidor. Este padrão permite escalabilidade horizontal através da adição de múltiplas instâncias do serviço consumidor.

As mensagens são estruturadas utilizando JSON para serialização, garantindo interoperabilidade e facilidade de debugging. Cada mensagem contém informações completas sobre o vídeo a ser processado, incluindo identificador único, caminho do arquivo e metadados relevantes.

## 5. Containerização e Deployment

### 5.1. Estratégia de Containerização

Cada microsserviço é containerizado individualmente utilizando Docker, permitindo deployment independente e isolamento de dependências. Os Dockerfiles são otimizados para produção, implementando builds multi-stage para reduzir tamanho das imagens finais.

A estratégia de containerização facilita deployment em diferentes ambientes, desde desenvolvimento local até produção em nuvem. Além disso, permite escalabilidade horizontal através de orquestradores como Kubernetes.

### 5.2. Orquestração com Docker Compose

O sistema utiliza Docker Compose para orquestração local, definindo todos os serviços necessários em um único arquivo de configuração. Esta abordagem simplifica o processo de setup para desenvolvimento e testes.

O docker-compose.yml define redes isoladas, volumes persistentes e variáveis de ambiente necessárias para operação do sistema. Além disso, configura dependências entre serviços, garantindo ordem correta de inicialização.

## 6. Considerações de Performance

### 6.1. Otimizações Implementadas

O sistema implementa várias otimizações para garantir performance adequada no processamento de vídeos. A extração de frames é otimizada para processar apenas intervalos necessários, reduzindo carga computacional.

O processamento de imagens utiliza algoritmos otimizados da biblioteca ZXing.Net, configurados para balancear precisão com velocidade de processamento. Além disso, implementa cache de resultados para evitar reprocessamento desnecessário.

### 6.2. Escalabilidade

A arquitetura de microsserviços permite escalabilidade granular, onde componentes com maior demanda podem ser escalados independentemente. O sistema de mensageria suporta múltiplas instâncias do serviço de processamento, distribuindo carga automaticamente.

Para cenários de alta demanda, o sistema pode ser facilmente adaptado para utilizar processamento paralelo de frames, reduzindo significativamente o tempo total de processamento de vídeos longos.

## 7. Segurança e Confiabilidade

### 7.1. Validações de Entrada

O sistema implementa validações rigorosas em múltiplas camadas, desde validação de formato de arquivo até verificação de integridade. Estas validações previnem ataques de upload malicioso e garantem qualidade dos dados processados.

### 7.2. Tratamento de Erros

Cada microsserviço implementa tratamento robusto de erros, com logging detalhado e recuperação automática quando possível. O sistema de mensageria implementa padrões de retry e dead letter queues para lidar com falhas temporárias.

## 8. Monitoramento e Observabilidade

### 8.1. Logging Estruturado

Todos os microsserviços implementam logging estruturado utilizando o framework de logging nativo do .NET. Os logs incluem informações contextuais relevantes, facilitando debugging e monitoramento operacional.

### 8.2. Métricas de Performance

O sistema coleta métricas básicas de performance, incluindo tempo de processamento de vídeos, taxa de sucesso e utilização de recursos. Estas métricas são essenciais para monitoramento da saúde do sistema em produção.

## 9. Conclusão

A arquitetura implementada atende completamente aos requisitos do Hackathon 7NETT, fornecendo uma base sólida para evolução futura do sistema da Visionary Analytics. A escolha de microsserviços garante flexibilidade e escalabilidade, enquanto as tecnologias selecionadas oferecem robustez e performance adequadas para processamento de vídeo em escala.

O sistema está preparado para extensões futuras, incluindo implementação de banco de dados NoSQL, notificações em tempo real via SignalR e processamento paralelo otimizado. A arquitetura modular facilita a adição de novos recursos sem impacto nos componentes existentes.

