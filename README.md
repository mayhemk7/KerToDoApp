# Ker's Daily Itinerary

A personal productivity application built with **Blazor, .NET 8, and .NET Aspire**. Ker's Daily Itinerary combines task management, bill scheduling, calendar organization, weather demonstrations, and a local AI playground into one application.

## Features

- **LLM Playground:** Experiment with locally hosted AI models using Ollama. Import GGUF models, configure system prompts, adjust inference parameters, and evaluate model performance.
- **To Do List:** Create, edit, archive, restore, and delete tasks.
- **Bills Calendar:** Schedule bills with due dates, times, and custom colors. Track upcoming and overdue payments, mark bills as paid, and manage archived entries.
- **Weather:** View a sample five-day weather forecast through the application's backend API.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 8 | Application framework |
| Blazor Interactive Server | Interactive web interface |
| .NET Aspire 9.5 | Application orchestration and service management |
| Ollama | Local LLM hosting and inference |
| GGUF | Supported local model format |
| JavaScript Interop | Browser local storage integration |
| HTML / CSS | User interface and styling |

## Getting Started

### Prerequisites

Before running the application, ensure you have:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the ASP.NET and web development workload, or the .NET CLI.
- [Ollama](https://ollama.com/download) (required only for the LLM Playground).
- Sufficient disk space and system memory for any local AI models you intend to run.

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/mayhemk7/KerToDoApp.git
```

**2. Navigate to the project directory**

```bash
cd KerToDoApp
```

**3. Restore NuGet dependencies**

```bash
dotnet restore KerToDoApp.sln
```

**4. Build the solution**

```bash
dotnet build KerToDoApp.sln
```

**5. Run the application**

Launch the .NET Aspire AppHost:

```bash
dotnet run --project KerToDoApp.AppHost
```

Alternatively, open `KerToDoApp.sln` in Visual Studio 2022, set `KerToDoApp.AppHost` as the startup project, and run the application.

Once started, the .NET Aspire dashboard provides access to the running services and web application endpoint.

Open the `webfrontend` endpoint displayed in the Aspire dashboard to access the application.

> **Note:** Aspire may assign different localhost ports depending on your environment. Use the endpoint displayed in the dashboard rather than assuming a fixed port.

---

## Application Guide

### 1. To Do List

The To Do List provides a straightforward way to organize daily tasks and track outstanding work.

**Adding Tasks**
1. Navigate to **To Do List**.
2. Enter a task in the input field.
3. Select **Submit** to add it to your active task list.

**Managing Tasks**

Each active task provides the following actions:

- **Edit:** Modify an existing task and save the changes.
- **Delete:** Permanently remove a task.
- **Archive:** Move a completed or inactive task into the archive without permanently deleting it.

**Managing Archived Tasks**

1. Select **View archived tasks**.
2. Review previously archived tasks.
3. Select **Restore** to return a task to the active list.
4. Select **Delete** to permanently remove an archived task.
5. Use **Delete all** to clear the entire archive.

Pressing `Escape` while editing a task cancels the edit.

**Data Persistence**

Tasks are automatically saved using browser local storage under:

```text
ker-todo-app-state
```

Your tasks remain available when reopening the application in the same browser profile, provided the browser's stored site data has not been cleared.

On the first visit, the application initializes the task list with example entries.

### 2. Bills Calendar

The Bills section provides a calendar-based interface for organizing upcoming payments and tracking due dates.

**Adding a Bill**

1. Navigate to **Bills**.
2. Select **+ Add bill**.
3. Enter the bill name.
4. Select the due date.
5. Enter the due time.
6. Choose a color to distinguish the bill visually.
7. Select **Add bill** to save it.

**Calendar Navigation**

- Use the previous and next arrows to navigate between months.
- Select **Today** to return to the current date.
- Select an individual calendar date to view its scheduled bills.
- Upcoming due dates are displayed alongside the calendar.

**Managing Bills**

Available actions include:

- **Edit:** Modify the bill name, due date, time, or color.
- **Mark Paid:** Remove a paid bill from the outstanding schedule.
- **Archive:** Move a bill into the archived section.
- **Delete:** Permanently remove an active bill.

**Managing Archived Bills**

1. Select **View archived bills**.
2. Review archived entries.
3. Select **Restore** to return a bill to the active schedule.
4. Select **Delete** to permanently remove an archived bill.

The calendar also separates past-due bills from upcoming payments to make outstanding obligations easier to identify.

**Data Persistence**

Bill information is automatically saved using browser local storage under:

```text
ker-todo-app-bills
```

### 3. Weather

The Weather page demonstrates retrieving information from the application's backend API service.

It displays a sample five-day forecast containing:

- Forecast date
- Temperature in Celsius
- Temperature in Fahrenheit
- Weather summary

> **Note:** This is currently a demonstration endpoint that generates sample weather data. It is not connected to a live weather provider.

### 4. Local LLM Playground

The LLM Playground provides an environment for experimenting with locally hosted language models without relying on an external AI API.

It uses **Ollama** to manage models and execute inference requests.

**Requirements**

- Ollama must be installed on the machine hosting the application.
- The Ollama service must be running.
- Ollama must be accessible at:

```text
http://localhost:11434
```

The playground is currently available only when the application runs in the Development environment.

**Model Management**

The Model Management section allows you to import and select local models.

**Importing a GGUF Model**

1. Navigate to the Home page.
2. Locate the LLM Playground.
3. Select **Upload GGUF Model**.
4. Choose a valid `.gguf` model file.
5. Wait for the upload and import process to finish.

The application:

- Validates the `.gguf` file extension.
- Checks the GGUF file signature.
- Creates a temporary model directory.
- Generates an Ollama Modelfile.
- Executes the Ollama model creation process.
- Refreshes the available model list.

Imported models are registered with Ollama under a generated custom model name.

The application accepts GGUF files up to 10 GB.

**Selecting a Model**

1. Select **Refresh Models** to retrieve the models currently available in Ollama.
2. Open the model selection dropdown.
3. Choose the model you want to experiment with.

**Model Configuration**

The playground provides several adjustable inference parameters.

| Parameter | Description |
|---|---|
| System Prompt | Defines the instructions and behavior of the AI assistant. |
| Temperature | Controls the variability of generated responses. |
| Maximum Tokens | Defines the maximum number of tokens generated per response. |

**Temperature**

The temperature setting ranges from `0.0` to `2.0`.

- Lower values generally produce more consistent and predictable responses.
- Higher values generally produce more varied and creative responses.

**Maximum Tokens**

The maximum token setting ranges from `1` to `4096`.

This controls the maximum number of tokens generated during an inference request.

**Running Inference**

1. Select an available model.
2. Configure the system prompt.
3. Adjust the temperature and maximum token settings.
4. Enter your prompt in the Prompt section.
5. Select **Run Inference**.
6. Wait for the model to generate a response.

The generated output appears in the Model Output section.

**Performance Metrics**

After inference completes, the playground displays:

- **Response Time:** Total time taken to generate the response.
- **Generated Tokens:** Number of tokens produced.
- **Tokens / Second:** Average generation throughput.

These metrics provide a basic way to compare model performance under different configurations.

Select **Clear** to reset the prompt, generated output, and status message.

> **Note:** Model performance depends on the hardware available, model size, and inference configuration. Only import model files from trusted sources.

---

## Project Structure

The solution is organized into separate projects to support application orchestration, backend services, and frontend functionality.

```text
KerToDoApp/
│
├── KerToDoApp.AppHost/
│   └── Aspire application orchestration
│
├── KerToDoApp.ApiService/
│   └── Backend API services
│
├── KerToDoApp.ServiceDefaults/
│   └── Shared service configurations
│
├── KerToDoApp.Web/
│   │
│   ├── Components/
│   │   ├── Layout/
│   │   │   └── Navigation and application layout
│   │   │
│   │   └── Pages/
│   │       ├── Home.razor
│   │       ├── Counter.razor
│   │       ├── Bills.razor
│   │       └── Weather.razor
│   │
│   ├── Models/
│   │   └── LLM and application data models
│   │
│   └── Services/
│       ├── OllamaService.cs
│       └── ModelImportService.cs
│
└── KerToDoApp.sln
```

### Architecture Overview

- **AppHost:** Coordinates the application projects through .NET Aspire.
- **ApiService:** Provides backend API functionality, including the sample weather endpoint.
- **ServiceDefaults:** Centralizes shared service configurations, telemetry, and health checks.
- **Web:** Hosts the Blazor frontend and application features.
- **OllamaService:** Communicates with the local Ollama API to retrieve models and execute inference.
- **ModelImportService:** Handles GGUF uploads, validation, and Ollama model registration.

---

## Troubleshooting

| Issue | Suggested Solution |
|---|---|
| Application fails to start | Verify the .NET 8 SDK installation and check the Aspire dashboard logs. |
| Cannot locate the application URL | Check the `webfrontend` endpoint in the Aspire dashboard. |
| LLM Playground cannot connect | Confirm Ollama is installed and running at `http://localhost:11434`. |
| No models appear | Start Ollama and select Refresh Models. |
| GGUF import fails | Verify the file format, file integrity, available disk space, and Ollama installation. |
| Inference takes too long | Try a smaller model or reduce the maximum token setting. |
| Tasks or bills disappear | Verify that you are using the same browser profile and that local storage has not been cleared. |

## Data Storage and Limitations

The current application uses browser local storage for task and bill persistence.

This means:

- Data is stored locally in the browser.
- Different browsers and devices maintain separate data.
- Clearing browser site data may permanently remove saved records.
- There is currently no account authentication or cloud synchronization for tasks and bills.

The LLM Playground uses a locally hosted Ollama instance rather than a cloud-based inference provider.

These design choices keep the current application relatively lightweight while providing opportunities for future expansion.

## Future Development

Potential improvements include:

- Database integration for persistent, centralized task and bill management.
- User authentication and personalized dashboards.
- Cross-device synchronization.
- Automated bill reminders and recurring payment schedules.
- Live weather API integration.
- Expanded LLM experimentation with model comparison and evaluation.
- AI-powered task prioritization and scheduling.
- Containerization and deployment through Docker.

## Contributing

Contributions and suggestions are welcome.

1. Fork the repository.
2. Create a feature branch.
3. Implement your changes.
4. Test the application.
5. Submit a pull request describing your improvements.

## License

No license is currently specified for this repository. Contact the repository owner before redistributing or reusing the project beyond the permissions granted by GitHub's default terms.
