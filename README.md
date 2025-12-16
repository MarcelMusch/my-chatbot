# My Chatbot

## Overview
This project is a simple chatbot application built using the OpenAI .NET library (version 2.8.0). It allows users to interact with an AI model in a conversational manner. The chatbot maintains context throughout the conversation, enabling more coherent and context-aware responses.

## Features
- Interactive chat interface.
- Context handling: The chatbot remembers the conversation history to provide relevant responses.
- Built with .NET 8 and the OpenAI .NET library.

## Prerequisites
- .NET 8 SDK installed.
- An OpenAI API key. You can obtain one from [OpenAI's API key page](https://platform.openai.com/account/api-keys).

## Setup
1. Clone this repository.
2. Navigate to the project directory.
3. Set the `OPENAI_API_KEY` environment variable with your OpenAI API key:
   ```bash
   export OPENAI_API_KEY="your-api-key"
   ```
4. (Optional) Set the `OPENAI_MODEL` environment variable to specify the model (default is `gpt-4o`).

## Running the Chatbot
1. Build the project:
   ```bash
   dotnet build
   ```
2. Run the chatbot:
   ```bash
   dotnet run
   ```
3. Start chatting! Type your messages and see the chatbot's responses. Type `exit` or `quit` to end the session.

## Code Structure
- `Program.cs`: Contains the main logic for the chatbot, including context handling and interaction with the OpenAI API.

## Example Usage
```
Interactive chat with context (type 'exit' or 'quit' to stop)

You: Hello, who are you?
Bot: I am an AI assistant here to help you.

You: What can you do?
Bot: I can answer questions, provide information, and assist with various tasks.

You: exit
```

## License
This project is licensed under the MIT License.