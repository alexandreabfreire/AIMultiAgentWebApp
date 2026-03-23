# Multi-Agent AI Orchestrator

High-impact AI architecture portfolio project demonstrating multi-agent orchestration using **Blazor Web App**, **Microsoft Agents**, and **Model Context Protocol (MCP)**.

This project showcases an advanced orchestration pattern composed of three specialized AI agents working collaboratively to interpret user queries and retrieve structured information about hotel services. It is designed as a demonstrative solution to highlight modern enterprise-grade AI architecture and the developer's expertise across multiple cutting-edge technologies.

---

## Overview

The system enables users to query whether a specific service exists within a hotel. The response is enriched with:

- Service name  
- Availability schedule  
- Service description  

The **Model Context Protocol (MCP)** is responsible for querying internal data sources to verify the existence of the requested service, ensuring accurate and context-aware responses.

The project adopts a **hybrid LLM strategy**:
- **Ollama** is used during development for local execution and rapid iteration  
- **OpenAI** is used in production to ensure scalability, performance, and access to state-of-the-art models  

---

## Architecture

The solution is built around a **multi-agent orchestration model**, composed of:

- **AnalyzerAgent**  
  Responsible for interpreting user intent and extracting the requested service.

- **NormalizerAgent**  
  Normalizes and structures intermediate data, preparing it for consistent downstream processing.

- **ResponseAgent**  
  Composes the final structured response including service name, availability, and description.

- **Orchestrator Service**  
  Coordinates agent execution, manages context flow, and ensures deterministic interaction between agents.

- **MCP (Model Context Protocol)**  
  Queries proprietary/internal data sources to validate the existence of the requested hotel service.

- **Blazor Web App UI**  
  Provides an interactive frontend for user interaction and structured visualization of responses.

---

## Key Features

- Multi-agent orchestration using Microsoft Agents  
- Integration with Model Context Protocol (MCP) for internal data querying  
- Context-aware service validation  
- Hybrid LLM strategy (Ollama for development, OpenAI for production)  
- Prompt-as-code strategy for agent definition  
- Structured response generation (service name, hours, description)  
- Modular and extensible architecture  
- Real-time interaction via Blazor Web App  
- **Integration tests implemented using MSTest and Moq** to ensure reliable orchestration and agent interaction

---

## Tech Stack

- .NET 8 / C#  
- Blazor Web App  
- Microsoft Agents SDK  
- Model Context Protocol (MCP)  
- Ollama (local development)  
- OpenAI API (production)  
- Large Language Models (LLMs)  
- MSTest + Moq for automated integration testing

---

## Flow

User Input → AnalyzerAgent → MCP (data lookup) → NormalizerAgent → ResponseAgent → Structured Output → UI Rendering

---

## Architecture Diagram

```mermaid
flowchart TD
    User -->|Input| WebApp[Blazor Web App]
    WebApp -->|Call| Orchestrator[OrchestratorService]

    Orchestrator --> Analyzer[AnalyzerAgent]
    Analyzer -->|Extract Service| MCP[Model Context Protocol]

    MCP -->|Service Data| Normalizer[NormalizerAgent]
    Normalizer -->|Normalized Data| Response[ResponseAgent]

    Response -->|Structured Output| WebApp
    WebApp -->|Render| UI[Service Details UI]