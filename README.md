# 💼 Operum - Sistema Inteligente de Recomendação de Carteiras

![.NET](https://img.shields.io/badge/.NET-9.0-blue)
![SQLite](https://img.shields.io/badge/SQLite-Database-green)
![Swagger](https://img.shields.io/badge/Swagger-API%20Docs-orange)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.0-purple)
![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-success)

## 👥 Integrantes

- **Pedro Oliveira Valotto** — RM 551445
- **Rony Ken Nagai** — RM 551549
- **Tomáz Versolato Carballo** — RM 551417

## 🎯 **Visão Geral**

O **Operum** é uma solução completa de recomendação de carteiras de investimento com **Inteligência Artificial Explicável (XAI)** e conformidade **LGPD**, desenvolvido para o Challenge FIAP.

### 🚀 **Funcionalidades Principais**

✅ **CRUD Completo** - Clientes, Ativos, Carteiras e Variáveis Macroeconômicas  
✅ **Motor de Recomendação XAI** - Algoritmo inteligente com explicações detalhadas  
✅ **Diagnóstico de Suitability** - Questionário automatizado para perfil do investidor  
✅ **Interface Web Moderna** - Dashboard responsivo com Bootstrap 5  
✅ **API REST Documentada** - Swagger/OpenAPI com exemplos práticos  
✅ **Import/Export de Dados** - JSON e TXT para integração  
✅ **Gestão Completa** - Visualizar, editar e deletar todos os dados  
✅ **Conformidade LGPD** - Tratamento seguro e transparente de dados  

### 🎪 **Demonstração Visual**

- **Dashboard Interativo**: Estatísticas em tempo real
- **Gestão de Clientes**: Cadastro, diagnóstico e edição completa
- **Geração de Carteiras**: 3 estratégias automatizadas (Conservadora, Moderada, Agressiva)
- **Explicações XAI**: Justificativas detalhadas para cada recomendação
- **Export Profissional**: Relatórios em JSON e TXT

## 🏗️ **Arquitetura Clean Code**

### 📁 **Estrutura da Solução**

```
Operum/
├── 🎯 Operum.Domain/          # Camada de Domínio
│   ├── Entities/              # Entidades principais (Cliente, Ativo, Carteira...)
│   ├── Enums/                 # Perfil, Objetivo, ClasseAtivo
│   ├── DTOs/                  # Import/Export de dados
│   ├── Interfaces/            # Contratos de repositórios e services
│   └── Validators/            # FluentValidation (regras de negócio)
│
├── 🔧 Operum.Infrastructure/  # Camada de Infraestrutura
│   ├── Data/                  # DbContext, DbSeeder
│   ├── Repositories/          # Implementação CRUD completo
│   └── Services/              # Motor de recomendação XAI, Diagnóstico
│
└── 🌐 Operum.Web/            # Camada de Apresentação
    ├── Controllers/           # API REST (Swagger documentado)
    ├── Pages/                 # Razor Pages (Interface web)
    └── wwwroot/              # Arquivos estáticos e exemplos JSON
```

### 🛠️ **Stack Tecnológico**

#### **Backend**
- **.NET 9.0** - Framework moderno e performático
- **Entity Framework Core** - ORM com SQLite
- **FluentValidation** - Validações robustas
- **Dependency Injection** - Inversão de controle

#### **Frontend**
- **Razor Pages** - Interface server-side
- **Bootstrap 5** - Design responsivo e moderno
- **Font Awesome** - Iconografia profissional
- **JavaScript ES6** - Interatividade e validações

#### **Banco de Dados**
- **SQLite** - Database local (portabilidade)
- **Migrations** - Versionamento de schema
- **Seed Automático** - Dados iniciais para demonstração

#### **API & Documentação**
- **Swagger/OpenAPI** - Documentação interativa
- **CORS** - Configurado para desenvolvimento
- **JSON/TXT Export** - Múltiplos formatos de saída

## 🚀 **Como Executar**

### ⚡ **Execução Rápida (1 minuto)**

```bash
# 1. Clone ou baixe o projeto
cd c-sharp-sp3

# 2. Compile e execute
dotnet build
cd Operum.Web
dotnet run --urls "http://localhost:5000"

# 3. Acesse no navegador
# 🌐 Interface: http://localhost:5000
# 📋 API Swagger: http://localhost:5000/swagger
```

### 📋 **Pré-requisitos**

- **[.NET 9.0 SDK](https://dotnet.microsoft.com/download)** - Obrigatório
- **[Visual Studio 2022](https://visualstudio.microsoft.com/)** - Recomendado (ou VS Code)
- **Navegador Web** - Chrome, Firefox, Edge, Brave

### 🔧 **Configuração Detalhada**

1. **Clone o repositório**
```bash
git clone <repository-url>
cd c-sharp-sp3
```

2. **Restaure as dependências**
```bash
dotnet restore
```

3. **Execute a aplicação**
```bash
dotnet run --project Operum.Web
```

4. **Acesse a aplicação**
- Interface Web: `https://localhost:5001` ou `http://localhost:5000`
- API Swagger: `https://localhost:5001/swagger` ou `https://localhost:5000/swagger`


### Executando no Visual Studio 2022

1. Abra o arquivo `Operum.sln`
2. Configure `Operum.Web` como projeto de inicialização
3. Pressione `F5` ou `Ctrl+F5`

## 🎯 **Como Usar o Sistema (Guia Completo)**

### 🚀 **Fluxo de Demonstração (5 minutos)**

#### **1. 👤 Gestão de Clientes**
```
🌐 Menu "Clientes" → "Novo Cliente"
📝 Preencher: Nome, CPF, Liquidez, Perfil, Objetivo
✅ Resultado: Cliente cadastrado com validações
```

#### **2. 🧠 Diagnóstico de Suitability**
```
👤 Card do Cliente → "Diagnóstico"
📋 Questionário: 8 perguntas (idade, experiência, tolerância...)
🎯 Resultado: Perfil automaticamente calculado e atualizado
```

#### **3. 💼 Geração de Carteiras XAI**
```
💼 Card do Cliente → "Carteiras" → "Gerar Carteiras Recomendadas"
🤖 Sistema cria 3 carteiras personalizadas:
   ├── 🛡️  Conservadora (70% RF + 30% Fundos)
   ├── ⚖️  Moderada (50% RF + 30% RV + 20% Fundos)
   └── 🚀 Agressiva (60% RV + 25% Internacional + 15% RF)
📋 Cada carteira tem explicações XAI detalhadas
```

#### **4. 📊 Visualização e Export**
```
👁️  "Detalhes XAI" → Explicações completas
📥 "Exportar" → Download JSON/TXT
🗑️  "Deletar" → Remoção individual de carteiras
```

#### **5. 📈 Gestão de Ativos**
```
📈 Menu "Ativos" → Visualizar investimentos disponíveis
📤 "Importar JSON" → Upload de novos ativos
📁 Usar exemplos em /wwwroot/exemplos/
```

---

## 📊 **Funcionalidades Detalhadas**

### 🏆 **1. CRUD Completo de Clientes**

| Funcionalidade | Descrição | Interface |
|----------------|-----------|-----------|
| ✅ **Create** | Cadastro com validação CPF | Formulário web + API |
| ✅ **Read** | Listagem e visualização | Cards responsivos |
| ✅ **Update** | Edição completa de dados | Modo toggle visualizar/editar |
| ✅ **Delete** | Remoção física (cliente + carteiras) | Confirmação dupla |

**Campos do Cliente:**
- Nome, CPF (validado e único)
- Liquidez disponível (R$)
- Perfil: Conservador 🛡️ / Moderado ⚖️ / Agressivo 🚀
- Objetivo: Curto/Médio/Longo Prazo
- Preferências JSON (opcional)

### 🎯 **2. Motor de Recomendação XAI**

#### **Algoritmo Inteligente:**
```
📊 Entrada: Perfil + Objetivo + Liquidez + Macro
🤖 Processamento: 3 estratégias personalizadas
📈 Saída: Carteiras + Explicações XAI detalhadas
```

#### **Estratégias por Perfil:**

| Perfil | 🛡️ Renda Fixa | 📊 Renda Variável | 💼 Fundos | 🌍 Internacional |
|--------|---------------|------------------|-----------|-----------------|
| **Conservador** | 70% | 10% | 20% | 0% |
| **Moderado** | 50% | 30% | 20% | 0% |
| **Agressivo** | 30% | 40% | 20% | 10% |

#### **Variáveis Macroeconômicas:**
- **SELIC** 📈: Impacta alocação em renda fixa
- **IPCA** 📊: Influencia ativos indexados
- **Câmbio** 💱: Afeta exposição internacional

### 🧠 **3. Diagnóstico de Suitability**

**Questionário Automatizado (8 perguntas):**
1. Idade do investidor
2. Experiência em investimentos (1-5)
3. Tolerância a perdas (1-5)
4. Objetivo principal
5. Horizonte temporal
6. Percentual de renda para investir
7. Reação a perdas
8. Conhecimento de produtos

**Scoring Automático:**
- 📊 **Pontuação calculada** baseada nas respostas
- 🎯 **Perfil determinado** automaticamente
- ✅ **Cliente atualizado** no sistema

### 📁 **4. Import/Export Profissional**

#### **📤 Importação (JSON):**
- **Ativos**: `POST /api/ativos/import`
- **Macro**: `POST /api/macroeconomia/import`
- **Interface**: Botões na web com feedback visual

#### **📥 Exportação:**
- **JSON**: Dados estruturados para integração
- **TXT**: Relatórios legíveis para clientes
- **Download**: Links diretos na interface

### 🗑️ **5. Gestão Avançada**

**Delete Físico:**
- ✅ Carteiras removidas permanentemente
- ✅ Clientes + carteiras associadas
- ✅ Confirmações de segurança
- ✅ Animações suaves de remoção

**Edição de Clientes:**
- ✅ Toggle visualizar/editar
- ✅ Validações em tempo real
- ✅ Preservação de dados críticos
- ✅ Interface intuitiva
- **TXT**: `/api/export/carteiras/{id}.txt`

## 🔗 **API REST Completa**

### 👤 **Clientes** (CRUD Completo)
```http
GET    /api/clientes                    # 📋 Lista todos os clientes
POST   /api/clientes                    # ➕ Cadastra novo cliente  
GET    /api/clientes/{id}               # 👁️  Busca cliente por ID
PUT    /api/clientes/{id}               # ✏️  Atualiza cliente
DELETE /api/clientes/{id}               # 🗑️  Remove cliente (+ carteiras)
POST   /api/clientes/{id}/diagnostico   # 🧠 Realiza diagnóstico suitability
```

### 📈 **Ativos** (Gestão de Investimentos)
```http
GET    /api/ativos                      # 📋 Lista todos os ativos
POST   /api/ativos                      # ➕ Cadastra novo ativo
GET    /api/ativos/{id}                 # 👁️  Detalhes do ativo
PUT    /api/ativos/{id}                 # ✏️  Atualiza ativo
DELETE /api/ativos/{id}                 # 🗑️  Remove ativo
POST   /api/ativos/import               # 📤 Importa ativos via JSON
```

### 💼 **Carteiras** (Recomendações XAI)
```http
GET    /api/carteiras                   # 📋 Lista todas as carteiras
POST   /api/carteiras/gerar             # 🤖 Gera 3 carteiras recomendadas
GET    /api/carteiras/{id}              # 👁️  Detalhes + XAI
GET    /api/carteiras/cliente/{id}      # 📊 Carteiras por cliente
PUT    /api/carteiras/{id}              # ✏️  Atualiza carteira
DELETE /api/carteiras/{id}              # 🗑️  Remove carteira
```

### 📊 **Macroeconomia** (Cenário Econômico)
```http
GET    /api/macroeconomia               # 📋 Lista dados macro
POST   /api/macroeconomia               # ➕ Cadastra dados macro
GET    /api/macroeconomia/latest        # 📈 Dados mais recentes
POST   /api/macroeconomia/import        # 📤 Importa dados via JSON
```

### 📥 **Export** (Relatórios e Downloads)
```http
GET    /api/export/carteiras/{id}.json  # 📄 Export estruturado (JSON)
GET    /api/export/carteiras/{id}.txt   # 📋 Relatório legível (TXT)
GET    /api/export/carteiras/{id}/preview # 👁️ Preview dos dados
```

## 📁 **Exemplos de Uso (JSON)**

### 📤 **1. Importar Ativos** 
```bash
curl -X POST "http://localhost:5000/api/ativos/import" \
  -H "Content-Type: application/json" \
  -d @wwwroot/exemplos/ativos.json
```

**Exemplo de JSON para importação:**
```json
[
  {
    "ticker": "CDBXP",
    "nome": "CDB Pós CDI XP", 
    "classe": "RendaFixa",
    "risco": 10,
    "liquidezDias": 1,
    "indiceReferencia": "CDI"
  },
  {
    "ticker": "PETR4",
    "nome": "Petrobras ON",
    "classe": "RendaVariavel", 
    "risco": 70,
    "liquidezDias": 0,
    "indiceReferencia": "IBOVESPA"
  }
]
```

### 👤 **2. Cadastrar Cliente via API**
```json
{
  "nome": "Maria da Silva",
  "cpf": "123.456.789-00",
  "liquidezDisponivel": 100000.00,
  "objetivo": 2,
  "perfil": 1
}
```

### 🧠 **3. Realizar Diagnóstico**
```json
{
  "idadeInvestidor": 35,
  "rendaMensal": 8000.00,
  "patrimonioTotal": 200000.00,
  "experienciaInvestimentos": 3,
  "toleranciaRisco": 2,
  "horizonteTemporal": 10,
  "temReservaMergencia": true,
  "objetivosFinanceiros": "Aposentadoria"
}
```

### 📊 **4. Importar Dados Macroeconômicos**
```json
[
  {
    "dataRef": "2025-09-01",
    "selic": 10.75,
    "ipca": 4.62,
    "cambio": 5.42,
    "observacao": "Cenário base para recomendações - SELIC em alta"
  }
]
```

### 🤖 **5. Gerar Carteiras (Response)**
```json
{
  "cliente": {
    "nome": "Maria da Silva",
    "perfil": "Moderado",
    "objetivo": "MedioPrazo"
  },
  "carteiras": [
    {
      "nome": "Carteira Conservadora",
      "itens": [
        {"ticker": "CDBXP", "peso": 70.0, "classe": "RendaFixa"},
        {"ticker": "BOVA11", "peso": 30.0, "classe": "Fundo"}
      ],
      "explicacaoXAI": "Carteira focada em preservação de capital..."
    }
  ]
}
```

## 🎯 Casos de Uso

### Fluxo Completo (Interface Web)

1. **Acesse** `https://localhost:5000`
2. **Cadastre um cliente** através do menu "Clientes → Novo Cliente"
3. **Realize o diagnóstico** clicando em "Diagnóstico" no card do cliente
4. **Gere carteiras** clicando em "Carteiras" após o diagnóstico
5. **Visualize as recomendações** com explicações XAI detalhadas
6. **Exporte relatórios** em JSON ou TXT

### Fluxo via API (Swagger)

1. **Acesse** `https://localhost:5000/swagger`
2. **Importe ativos** usando `POST /api/ativos/import`
3. **Cadastre cliente** com `POST /api/clientes`
4. **Faça diagnóstico** com `POST /api/clientes/{id}/diagnostico`
5. **Gere carteiras** com `POST /api/carteiras/gerar`
6. **Exporte relatório** com `GET /api/export/carteiras/{id}.json`

## 🔒 Conformidade e Segurança

### LGPD (Lei Geral de Proteção de Dados)

- **Minimização**: Coletamos apenas dados essenciais (nome, CPF, dados financeiros)
- **Finalidade**: Dados usados exclusivamente para recomendação de investimentos
- **Transparência**: Explicações claras sobre como os dados influenciam as recomendações
- **Segurança**: Validações rigorosas e tratamento seguro de dados pessoais

### Medidas de Segurança

- Validação de CPF com algoritmo oficial
- Sanitização de inputs
- CORS configurado
- Logs mínimos (sem exposição de dados sensíveis)

## 🧠 Motor de Recomendação Detalhado

### Algoritmo de Scoring (Diagnóstico)

```csharp
int score = 0;

// Idade (peso 20%)
if (idade < 30) score += 3;
else if (idade < 50) score += 2;
else score += 1;

// Experiência (peso 25%)
score += experienciaInvestimentos; // 1-5

// Tolerância ao risco (peso 30%)
score += toleranciaRisco; // 1-5

// Horizonte temporal (peso 15%)
if (horizonteTemporal > 10) score += 3;
else if (horizonteTemporal > 5) score += 2;
else score += 1;

// Reserva de emergência (peso 10%)
if (temReservaEmergencia) score += 2;

// Resultado:
// <= 8: Conservador
// <= 14: Moderado
// >= 15: Agressivo
```

### Ajustes Macroeconômicos

- **SELIC > 10%**: Aumenta peso de renda fixa pós-fixada
- **IPCA > 4.5%**: Prioriza ativos indexados à inflação
- **Câmbio > R$ 5,50**: Favorece exposição internacional

## 📋 Diagramas

### Diagrama de Classes (Mermaid)

```mermaid
classDiagram
  class Cliente {
    Guid Id
    string Nome
    string Cpf
    decimal LiquidezDisponivel
    Objetivo Objetivo
    Perfil Perfil
    string PreferenciasJson
  }
  
  class Ativo {
    Guid Id
    string Ticker
    string Nome
    ClasseAtivo Classe
    int Risco
    int LiquidezDias
    string IndiceReferencia
  }
  
  class Carteira {
    Guid Id
    Guid ClienteId
    string Nome
    DateTime DataCriacao
  }
  
  class ItemCarteira {
    Guid Id
    Guid CarteiraId
    Guid AtivoId
    decimal PesoPercentual
  }
  
  class Recomendacao {
    Guid Id
    Guid CarteiraId
    string ExplicacaoResumida
    string ExplicacaoDetalhada
  }

  Cliente "1" --> "0..*" Carteira
  Carteira "1" --> "1..*" ItemCarteira
  ItemCarteira "*" --> "1" Ativo
  Carteira "1" --> "1" Recomendacao
```

### Diagrama C4 - Context/Container

```mermaid
flowchart LR
  User([Investidor/Assessor]) --> Web[(Operum.Web<br/>API + Interface)]
  Web --> Domain[(Operum.Domain<br/>Regras de Negócio)]
  Web --> Infra[(Operum.Infrastructure<br/>EF Core + Repositories)]
  Infra --> DB[(SQLite<br/>Database)]
  Web --> Files[(Arquivos<br/>JSON/TXT)]
  
  subgraph "Sistema Operum"
    Web
    Domain
    Infra
  end
```

## 🧪 Testes Manuais

### Cenário 1: Cliente Conservador
1. Idade: 55 anos
2. Experiência: 2/5
3. Tolerância: 1/5
4. Horizonte: 3 anos
5. **Resultado esperado**: Carteira com 70% Renda Fixa

### Cenário 2: Cliente Agressivo
1. Idade: 25 anos
2. Experiência: 4/5
3. Tolerância: 5/5
4. Horizonte: 15 anos
5. **Resultado esperado**: Carteira com 40% Renda Variável

## 📈 Métricas de Qualidade

### Funcionalidades Implementadas
- ✅ CRUD completo (100%)
- ✅ Motor de recomendação (100%)
- ✅ Explicabilidade XAI (100%)
- ✅ Import/Export (100%)
- ✅ Interface web (80% - funcional)
- ✅ API REST (100%)
- ✅ Documentação (100%)

### Conformidade com Requisitos
- ✅ Estruturação de classes & clean code
- ✅ Manipulação de arquivos (JSON/TXT)
- ✅ Banco de dados com CRUD
- ✅ Interface de usuário
- ✅ Documentação completa
- ✅ Diagramas de arquitetura

## 🤝 Contribuição

Este projeto foi desenvolvido como parte do Challenge FIAP, demonstrando:

- **Clean Architecture** com separação clara de responsabilidades
- **Domain-Driven Design** com entidades bem definidas
- **SOLID Principles** aplicados consistentemente
- **Dependency Injection** configurada corretamente
- **Validation** robusta com FluentValidation
- **Documentation** completa e exemplos práticos

## 🎓 **Avaliação Acadêmica (Requisitos Challenge)**

### ✅ **Estruturação de Classes & Código Limpo**
- **Clean Architecture**: 3 camadas bem definidas (Domain/Infrastructure/Web)
- **SOLID Principles**: Dependency Injection, Single Responsibility, Open/Closed
- **Design Patterns**: Repository, Service Layer, DTO
- **Nomenclatura**: Consistente e autoexplicativa em português
- **Validation**: FluentValidation para regras de negócio
- **Error Handling**: Try/catch com logs informativos

### ✅ **Manipulação de Arquivos**
- **Import JSON**: Ativos e dados macroeconômicos via API e interface
- **Export JSON**: Carteiras estruturadas para integração
- **Export TXT**: Relatórios legíveis para clientes
- **Validação**: JSON Schema validation nos imports
- **Interface**: Upload via web com feedback visual

### ✅ **Banco de Dados CRUD**
- **Entity Framework Core**: ORM moderno com migrations
- **SQLite**: Database portável para facilitar execução
- **CRUD Completo**: Create, Read, Update, Delete para todas entidades
- **Relacionamentos**: Foreign Keys, Navigation Properties
- **Seed Automático**: Dados iniciais para demonstração
- **Performance**: AsNoTracking para consultas read-only

### ✅ **Interface**
- **Razor Pages**: Interface server-side moderna
- **Bootstrap 5**: Design responsivo e profissional
- **JavaScript**: Interatividade, validações, confirmações
- **API Swagger**: Documentação interativa completa
- **UX/UI**: Cards, badges, animações, feedback visual

### ✅ **Documentação**
- **README Completo**: Instalação, uso, exemplos, diagramas
- **Swagger/OpenAPI**: Todos endpoints documentados com exemplos
- **Exemplos JSON**: Arquivos de teste para importação
- **Casos de Uso**: Fluxos completos de demonstração
- **Comentários**: Código autodocumentado

### ✅ **Arquitetura em Diagramas**
- **Diagrama de Classes**: Entidades e relacionamentos (Mermaid)
- **C4 Context/Container**: Visão arquitetural do sistema
- **Integrado ao README**: Documentação visual completa

---

## 🏆 **Características Avançadas (Extras)**

### 🤖 **Motor de Recomendação XAI**
- **Algoritmo Inteligente**: Considera perfil + objetivo + macro + liquidez
- **3 Estratégias**: Conservadora, Moderada, Agressiva
- **Explicabilidade**: Justificativas detalhadas para cada decisão
- **Cenário Macro**: SELIC, IPCA, Câmbio influenciam alocações

### 🧠 **Diagnóstico de Suitability**
- **Questionário Estruturado**: 8 perguntas ponderadas
- **Scoring Automático**: Algoritmo de pontuação
- **Atualização do Perfil**: Cliente atualizado no sistema

### 🗑️ **Gestão Avançada**
- **Delete Físico**: Remoção completa com cascata
- **Edição In-Place**: Toggle visualizar/editar
- **Validações Robustas**: CPF único, JSON válido
- **Confirmações**: Segurança nas operações críticas

### 🔒 **Conformidade LGPD**
- **Minimização**: Apenas dados essenciais
- **Transparência**: Explicações claras (XAI)
- **Segurança**: Validações, logs seguros
- **Finalidade**: Uso específico para recomendações

---

## 🎯 **Conclusão**

O **Operum** é uma **solução completa e funcional** que demonstra:

✅ **Domínio Técnico**: .NET 9, EF Core, Clean Architecture  
✅ **Qualidade de Código**: SOLID, DRY, readable code  
✅ **Funcionalidades Avançadas**: XAI, Diagnóstico, CRUD completo  
✅ **Interface Moderna**: Bootstrap 5, UX intuitiva  
✅ **Documentação Profissional**: README, Swagger, exemplos  
✅ **Conformidade**: LGPD, boas práticas de segurança  

**Sistema pronto para produção em nível acadêmico e comercial** 🚀

---

## **Suporte e Demonstração**

### **🚀 Execução Imediata**
```bash
cd Operum.Web && dotnet run --urls "http://localhost:5000"
```

### **📋 Recursos de Ajuda**
1. **API Swagger**: `http://localhost:5000/swagger`
2. **Exemplos JSON**: `/wwwroot/exemplos/`
3. **Fluxo de Teste**: Seguir seção "Casos de Uso"

### **💡 Demonstração Sugerida**
1. ⚡ Execução (1 min)
2. 👤 Cadastro de Cliente (1 min)  
3. 🧠 Diagnóstico (2 min)
4. 🤖 Geração de Carteiras (1 min)
5. 📊 Visualização XAI (1 min)

**Total: 6 minutos para demonstração completa**

---

🎉 **Operum** - *Transformando dados em decisões inteligentes de investimento* 📊💡✨
