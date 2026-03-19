# CLAUDE.md

This file guides Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This project is an MCP Server that will be deployed to an Azure app service. It is accessable to any client through oauth2. It has tools and resources that can be used to analyze an API's openapi specification and use it as context when a user asks questions about how the api works or wants documentation regarding the api.

## Tech Stack

- **Backend**: .NET 10.0, ASP.NET Core Web API


## Common Commands

### Backend

The backend uses .NET 10. Run all commands in the `McpServer/` directory: 


## Architecture

[Claude maps out file structure and tries identifying architectural patterns]

## Code Style

- DRY
- Separation of concerns 

- General:
    - Prefer writing clear code and use inline comments sparingly
- C#: 
    - 4-space indent
    - `PascalCase` for classes/methods
    - `_camelCase` for private fields
    - `camelCase` for local variables, parameters
    - Prefer primary constructors where possible
    - Use auto-properties, and `field` if necessary
    - Write XML comments on all classes, methods, properties and fields
    - Tests:
        - `<ClassName>Tests` for test class
        - `<MethodName>_<Conditions>_<AssertedOutcome>` for test methods (never `Async` suffix)
        - Arrange, Act, Assert pattern (comment each section in method)
- Commits: 
    - Use Conventional Commit format
    - **Commit Types:** `feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `chore:`
    - **Scopes:** `web`, `api`, `docker`

## Model Context Protocol (MCP) Servers
Must always be sse

### Shadcn UI MCP

When working with Shadcn UI components, always use the Shadcn MCP server to browse available component repositories, search for specific components and install components. Never run terminal commands directly.
