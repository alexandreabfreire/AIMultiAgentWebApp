# Multi-Agent AI Orchestrator

High-impact AI architecture portfolio project demonstrating advanced AI orchestration using **Blazor Web App**, **Microsoft Semantic Kernel**, and **Retrieval-Augmented Generation (RAG)**.

This project showcases a modern AI-driven architecture combining **semantic search (embeddings)**, **vector database retrieval**, **conversational memory**, and **LLM-based response generation** to provide intelligent answers about hotel services.

---

## Overview

The system allows users to query hotel services in natural language, such as:

> "Tem spa?"  
> "Qual o horário da piscina?"  
> "Quais dias o restaurante abre?"

The response is generated using:

- **RAG (Retrieval-Augmented Generation)** for knowledge retrieval  
- **Embeddings** to semantically match user intent  
- **Vector Store** to store and retrieve knowledge chunks  
- **Memory (chat history)** for conversational context  
- **LLM** to generate natural language responses  

---

## Architecture

The system follows a **RAG-based multi-agent architecture** with clear separation of concerns.

### Core Components

- **Orchestrator Service**  
  Central coordinator responsible for managing the full flow: memory → retrieval → LLM generation.

- **RagIndexer**  
  Converts hotel service documents into embeddings and stores them in the vector database.

- **RagRetrieverAgent**  
  Performs semantic search over the vector store to retrieve relevant knowledge chunks.

- **Vector Store**  
  Stores embeddings of hotel service documents and supports similarity search.

- **Embedding Provider**  
  Abstraction for generating embeddings:
  - Ollama (`embeddinggemma`) for development  
  - OpenAI (`text-embedding-3-small`) for production  

- **Memory Service**  
  Maintains conversation history for multi-turn interactions.

- **Response Generator Agent**  
  Generates final user response using:
  - retrieved RAG context  
  - conversation memory  
  - system prompt (.md)

- **Blazor Web App UI**  
  Provides interactive chat interface.

---

## Key Features

- Full **RAG (Retrieval-Augmented Generation)** pipeline  
- Semantic search using embeddings + vector similarity  
- Conversational memory for context-aware responses  
- Hybrid AI architecture (retrieval + generative models)  
- Modular and extensible design  
- Prompt-as-code using `.md` files  
- Reduced hallucinations via grounded retrieval  
- Real-time chat via Blazor Web App  
- Clean separation: Indexer / Retriever / Generator  
- Integration tests using MSTest + Moq  

---

## Tech Stack

- .NET 8 / C#  
- Blazor Web App  
- Microsoft Semantic Kernel  
- Ollama (local AI runtime)  
- OpenAI API (production-ready)  
- Vector embeddings  
- In-memory Vector Store (extensible)  
- MSTest + Moq  

---

## AI Models Used

### 🔹 Ollama (Development)

- `phi3` → local chat model  
- `embeddinggemma` → embedding generation  

### 🔹 OpenAI (Production)

- `gpt-4.1-mini` → chat completion  
- `text-embedding-3-small` → embeddings  

---

## RAG Flow

User Input  
→ Memory (retrieve history)  
→ RagRetrieverAgent (vector search)  
→ Vector Store (similarity search)  
→ Retrieved Documents (topK chunks)  
→ Response Generator Agent (LLM)  
→ Final Answer  
→ Memory update  

---

## Architecture Diagram

```mermaid
flowchart TD
    User -->|Input| WebApp[Blazor Web App]
    WebApp -->|Call| Orchestrator[Orchestrator Service]

    Orchestrator --> Memory[Memory Service]
    Memory -->|History| Orchestrator

    Orchestrator --> Retriever[RagRetrieverAgent]
    Retriever --> VectorStore[Vector Store]

    VectorStore -->|Top-K Documents| Orchestrator

    Orchestrator --> Response[Response Generator Agent]
    Memory -->|Conversation Context| Response

    Response -->|Final Answer| WebApp
    WebApp -->|Render| UI[Chat UI]
```

## Knowledge Base (RAG Documents)

The system is powered by structured documents:

- Spa (horários, serviços)  
- Restaurante (buffet, horários)  
- Piscina (disponibilidade)  
- Academia (funcionamento)  

Each document is:

- chunked (`Content` field)  
- embedded  
- stored in vector store  
- retrieved via semantic similarity  

---

## Design Highlights

- No MCP (Model Context Protocol) dependency  
- Fully RAG-driven retrieval layer  
- Stateless retrieval agents  
- Pluggable embedding providers  
- Clean separation between:

  - ingestion (Indexer)  
  - retrieval (Retriever)  
  - generation (LLM)  