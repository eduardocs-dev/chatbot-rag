ChatBot RAG

A chatbot API built with ASP.NET Core and Ollama, capable of answering questions using uploaded documents through Retrieval-Augmented Generation (RAG).

Features

- Upload PDF, TXT and DOCX files
- Automatic document chunking
- Embedding generation with Nomic Embeddings
- Cosine similarity search
- Retrieval-Augmented Generation (RAG)
- Conversation history support
- Optional document search per request
- Local execution with Ollama

Technologies

- ASP.NET Core 8
- Ollama
- Nomic Embeddings
- C#
- JSON Persistence

How it Works

1. Upload a document
2. The document is split into chunks
3. Embeddings are generated for each chunk
4. Chunks are stored locally
5. A user asks a question
6. The most relevant chunks are retrieved
7. The context is sent to the LLM
8. The model generates an answer based on the retrieved information

Endpoints

Send Message

POST /api/chat

Upload Document

POST /api/chat/upload

Clear Context

POST /api/chat/clear

Future Improvements

- Vector database integration
- Multi-document support
- Hybrid search (keyword + embeddings)
- Conversation summarization
- Streaming responses
- Authentication and user sessions

Project Status:

 - In active development.
