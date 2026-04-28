# Food Delivery - Arquitetura Distribuída (v1 - RabbitMQ)

Este projeto demonstra a implementação de uma arquitetura de microserviços moderna para um sistema de Food Delivery, utilizando o padrão **Saga Coreografada** para garantir a consistência entre os domínios de Pedidos e Estoque.

## 🚀 Tecnologias e Ferramentas
- **Linguagem:** .NET 10 (C#)
- **Mensageria:** RabbitMQ + MassTransit
- **Banco de Dados:** PostgreSQL (Entity Framework Core)
- **Containerização:** Docker & Docker Compose
- **Monitoramento:** ASP.NET Core Health Checks & HealthChecks-UI
- **Documentação:** Swagger (OpenAPI)

## 🏗️ Padrões de Projeto & Arquitetura
- **Saga Pattern (Coreografia):** Gestão distribuída de transações entre microserviços.
- **SOLID Principles:** Foco em manutenibilidade e baixo acoplamento.
- **Observabilidade:** Endpoints de saúde integrados para monitoramento proativo de infraestrutura.

## 📊 Observabilidade (Health Checks)
O sistema possui um dashboard de monitoramento em tempo real acessível em `/monitor`, que valida a saúde de:
- Conectividade com o Broker (RabbitMQ)
- Estado do Barramento (MassTransit)
- Persistência de Dados (PostgreSQL)

## 🛠️ Como Executar
1. Certifique-se de ter o Docker instalado (ambiente WSL2 recomendado).
2. Clone o repositório.
3. Na raiz do projeto, execute:
   ```bash
   docker-compose up -d


4. Aceda ao Swagger da API em: https://localhost:44380/swagger

5. Aceda ao Monitor em: https://localhost:44380/monitor
