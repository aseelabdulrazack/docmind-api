# DocMind API

A RAG (Retrieval-Augmented Generation) document Q&A backend built with ASP.NET Core.

## Tech Stack
- ASP.NET Core / .NET 10
- PostgreSQL + pgvector (vector similarity search)
- Ollama + nomic-embed-text (local embeddings)
- Groq API + LLaMA 3.3 70B (LLM inference)
- Docker

## Features
- Upload text documents
- Generate and store vector embeddings
- Semantic similarity search using pgvector
- RAG pipeline: retrieve relevant docs + generate grounded answers

## Endpoints
- `POST /api/document/upload` — Upload a document
- `POST /api/document/query` — Ask a question (full RAG pipeline)
- `POST /api/document/search` — Semantic similarity search

## Setup
1. Install Docker and run PostgreSQL with pgvector
2. Install Ollama and pull nomic-embed-text model
3. Set GROQ_API_KEY environment variable
4. Run `dotnet run`
