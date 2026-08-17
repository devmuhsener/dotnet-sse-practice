# SSE Practice Project

This project is a hands-on practice implementation for Server-Sent Events (SSE). It includes both a server-side implementation and a client-side consumer.

## Project Structure

- **SseServer**: An ASP.NET Core application that streams server-sent events to clients.
- **SseClient**: A client application to consume the SSE stream from the server.

## Getting Started

### Prerequisites

- .NET SDK (check `global.json` or project files for version requirements, typically .NET 8 or later).

### Running the Server

1. Navigate to the `SseServer` directory.
2. Run the application:
   ```bash
   dotnet run
   ```
3. The server will start and typically expose an endpoint at `/Messages`.

### Running the Client

1. Navigate to the `SseClient` directory.
2. Run the application:
   ```bash
   dotnet run
   ```
3. Ensure the client is configured to point to the correct URL where the server is running.

## Purpose

This project is intended solely for educational purposes to understand the mechanics of Server-Sent Events using .NET.
