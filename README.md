# Multi-Agent AI Orchestrator

High-impact AI architecture portfolio project demonstrating advanced AI orchestration using **Blazor Web App**, **Microsoft Semantic Kernel**, and **Model Context Protocol (MCP)**.

This project showcases a modern AI-driven architecture that combines **semantic search (embeddings)**, **contextual memory**, and **LLM-based response generation** to provide intelligent, context-aware answers about hotel services.

---

## Overview

The system enables users to query hotel services in natural language, such as:

> "Tem spa?"  
> "Qual o horário?"  
> "Quero restaurante"

The response is enriched with:

- Service name  
- Availability schedule  
- Contextual explanation  

The system uses:

- **Embeddings** to semantically match user intent with available services  
- **Memory (chat history)** to maintain conversational context  
- **MCP (Model Context Protocol)** to validate and retrieve structured service data  
- **LLM** to generate natural, user-friendly responses  

---

## Architecture

The solution evolved from a traditional multi-agent pipeline to a more efficient **AI orchestration architecture combining semantic search and conversational memory**.

### Core Components

- **Orchestrator Service**  
  Central coordinator responsible for managing the full AI flow, including embeddings, memory, MCP lookup, and response generation.

- **Embedding Service**  
  Performs semantic search using vector similarity to identify the most relevant hotel service based on user input.

- **Embedding Provider**  
  Abstraction for embedding generation:
  - Ollama (`embeddinggemma`) for development  
  - OpenAI (`text-embedding-3-small`) ready for production  

- **Memory Service**  
  Maintains conversation history, enabling contextual and multi-turn interactions.

- **Contextualizer Agent**  
  Generates a short explanation of the selected service.

- **Response Generator Agent**  
  Produces the final natural language response using structured data + conversation context.

- **MCP (Model Context Protocol)**  
  Responsible for querying internal data sources and validating service availability.

- **Blazor Web App UI**  
  Provides an interactive interface for user queries and response visualization.

---

## Key Features

- Semantic search using **embeddings (vector similarity)**  
- Conversational memory for **context-aware responses**  
- Hybrid AI architecture (symbolic + neural)  
- Reduced LLM calls for improved performance  
- Modular and extensible design  
- Prompt-as-code using `.md` files  
- Context-aware multi-turn conversations  
- Real-time interaction via Blazor Web App  
- Integration tests using **MSTest + Moq**  
- Clean separation of concerns (Orchestrator, Agents, Providers)

---

## Tech Stack

- .NET 8 / C#  
- Blazor Web App  
- Microsoft Semantic Kernel  
- Model Context Protocol (MCP)  
- Ollama (local AI runtime)  
- OpenAI API (production-ready)  
- Vector embeddings (semantic search)  
- MSTest + Moq  

---

## AI Models Used

### 🔹 Ollama (Development)

- `phi3` → lightweight LLM for fast local inference  
- `embeddinggemma` → embedding model for semantic search  

### 🔹 OpenAI (Production)

- `gpt-4.1-mini` → chat completion  
- `text-embedding-3-small` → embeddings  

---

## Flow

User Input  
→ Memory (retrieve history)  
→ Embedding Service (semantic match)  
→ MCP (validate service + get data)  
→ Contextualizer Agent (generate explanation)  
→ Response Generator Agent (LLM with memory)  
→ Response  
→ Memory update  

---

## Architecture Diagram

```mermaid
flowchart TD
    User -->|Input| WebApp[Blazor Web App]
    WebApp -->|Call| Orchestrator[Orchestrator Service]

    Orchestrator --> Memory[Memory Service]
    Memory -->|History| Orchestrator

    Orchestrator --> Embedding[Embedding Service]
    Embedding -->|Best Match| MCP[Model Context Protocol]

    MCP -->|Service Data| Context[Contextualizer Agent]
    Context -->|Explanation| Orchestrator

    Orchestrator --> Response[Response Generator Agent]
    Memory -->|Conversation Context| Response

    Response -->|Final Answer| WebApp
    WebApp -->|Render| UI[Chat UI]