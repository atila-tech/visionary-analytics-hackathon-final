## Fase 2: Planejar arquitetura e estrutura do projeto

- [x] Definir os microsserviços necessários (API de Upload, Serviço de Processamento de Vídeo, API de Consulta).
- [x] Escolher as tecnologias específicas para cada componente (ex: FFMpegCore para vídeo, RabbitMQ para mensageria).
- [x] Esboçar a arquitetura geral do sistema (diagrama).
- [x] Detalhar a estrutura de pastas e projetos .NET.
- [x] Definir modelos de dados para vídeos, QR Codes e status de processamento.

## Fase 3: Configurar ambiente de desenvolvimento e criar projeto .NET 8

- [x] Instalar .NET 8 SDK no ambiente.
- [x] Criar solução .NET com múltiplos projetos.
- [x] Configurar referências entre projetos.

## Fase 4: Implementar API de Upload e Fila de Processamento

- [x] Criar modelos de dados compartilhados no projeto Shared.Models.
- [x] Implementar controller de upload de vídeo na VideoUpload.API.
- [x] Adicionar pacotes NuGet necessários (RabbitMQ.Client).
- [x] Configurar serviço de mensageria para publicar mensagens na fila.
- [x] Implementar validação de arquivos de vídeo (.mp4, .avi).

## Fase 5: Implementar Serviço de Decodificação e Análise de Vídeo

- [x] Implementar VideoProcessor com FFMpegCore para extração de frames.
- [x] Integrar ZXing.Net para detecção de QR Codes.
- [x] Criar RabbitMqConsumer para processar mensagens da fila.
- [x] Implementar armazenamento de resultados em memória.
- [x] Configurar Worker Service para execução contínua.

## Fase 6: Implementar API de Consulta de Status e Resultados

- [x] Criar ResultController com endpoints de status e resultados.
- [x] Implementar ResultQueryService para consultas.
- [x] Configurar CORS e Swagger para documentação.
- [x] Testar endpoints de consulta.

## Fase 7: Configurar Docker e Mensageria (RabbitMQ)

- [x] Criar Dockerfiles para cada microsserviço.
- [x] Configurar docker-compose.yml com todos os serviços.
- [x] Instalar Docker e docker-compose no ambiente.
- [x] Configurar volumes e redes para comunicação entre containers.

## Fase 8: Testar e validar a implementação

- [x] Compilar solução sem erros.
- [x] Corrigir problemas de ambiguidade no código.
- [x] Validar configurações do Docker.

## Fase 9: Documentar a solução e preparar entregáveis

- [x] Criar README.md principal do projeto.
- [x] Documentar arquitetura detalhada (ARCHITECTURE.md).
- [x] Criar guia de deployment (DEPLOYMENT_GUIDE.md).
- [x] Documentar APIs REST (API_DOCUMENTATION.md).
- [x] Criar guia completo de testes (TESTING_GUIDE.md).

## Fase 10: Entregar projeto completo ao usuário

- [ ] Empacotar todos os arquivos do projeto.
- [ ] Criar arquivo ZIP com código fonte e documentação.
- [ ] Entregar ao usuário com instruções de execução.


