# Quiz Trivia App

## Overview
The Quiz Trivia App is a web-based application that allows users to participate in quizzes by answering questions. The application is built using C# and .NET, leveraging the MVC architecture to separate concerns and enhance maintainability.

## Project Structure
The project is organized into several folders, each serving a specific purpose:

- **Models**: Contains the data models for the application.
  - `Question.cs`: Represents a quiz question.
  - `Answer.cs`: Represents an answer to a quiz question.
  - `User.cs`: Represents a user participating in the quiz.

- **Data**: Contains the database context and migration files.
  - `QuizContext.cs`: Manages the database connection and access to the models.
  - `Migrations`: Contains migration files for managing database schema changes.

- **Services**: Contains business logic for the application.
  - `QuizService.cs`: Manages quiz-related operations such as retrieving questions and calculating scores.

- **Controllers**: Handles HTTP requests and responses.
  - `QuizController.cs`: Manages quiz-related endpoints.

- **Views**: Contains the user interface components.
  - `QuizView.cshtml`: Displays the quiz interface to the user.

- **Program.cs**: The entry point of the application.

- **Startup.cs**: Configures services and the application's request pipeline.

- **appsettings.json**: Contains configuration settings for the application.

## Setup Instructions
1. Clone the repository:
   ```
   git clone <repository-url>
   ```

2. Navigate to the project directory:
   ```
   cd QuizTriviaApp
   ```

3. Restore the dependencies:
   ```
   dotnet restore
   ```

4. Update the database:
   ```
   dotnet ef database update
   ```

5. Run the application:
   ```
   dotnet run
   ```

## Usage
- Access the application in your web browser at `http://localhost:5000`.
- Participate in quizzes by answering the questions presented on the quiz interface.

## Contributing
Contributions are welcome! Please submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for details.