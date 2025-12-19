# InventoryService

## 📦 Descrição
O **InventoryService** é um serviço back-end desenvolvido em **ASP.NET Core**, com o objetivo de gerenciar ordens e controle de estoque em um contexto de aplicações distribuídas.

O projeto foi criado como **desafio técnico**, com foco em boas práticas de desenvolvimento, organização de código, padrões REST e integração com mensageria.

---

## 🧠 Objetivo do Projeto
- Praticar o desenvolvimento de **APIs REST** com ASP.NET Core  
- Aplicar **Dependency Injection** corretamente  
- Trabalhar com **Entity Framework Core**  
- Integrar mensageria usando **RabbitMQ**  
- Simular um cenário real de atualização de estoque baseada em eventos  

---

## ⚙️ Tecnologias Utilizadas
- **C#**
- **ASP.NET Core**
- **Entity Framework Core**
- **Banco de Dados InMemory**
- **RabbitMQ**
- **Swagger / OpenAPI**

---

## 🧩 Funcionalidades Implementadas

### 📌 Ordens
- CRUD completo de ordens via `OrdensController`
- Enumeração para status da ordem (`StatusOrdem`)

### 📌 Estoque
- Serviço de estoque (`EstoqueService`) integrado ao banco
- Atualização automática de estoque a partir de eventos de pedidos confirmados

### 📌 Mensageria
- Consumo de eventos através do `OrderConfirmedConsumer`
- Integração com RabbitMQ para comunicação assíncrona entre serviços

### 📌 Documentação
- Swagger configurado para documentação e testes da API

---

## 🏗️ Arquitetura e Boas Práticas
- Estrutura modular e organizada
- Uso correto de **Dependency Injection**
- Conformidade com **padrões REST**
- Código preparado para expansão e escalabilidade
- Banco em memória utilizado para facilitar testes e desenvolvimento local

---

## 🚀 Como Executar o Projeto

### Pré-requisitos
- .NET SDK instalado
- RabbitMQ em execução (local ou via container)

### Passos
1. Clone o repositório:
   ```bash
   git clone https://github.com/seu-usuario/InventoryService.git
