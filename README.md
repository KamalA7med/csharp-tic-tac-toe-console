# ❌🅾 C# Tic-Tac-Toe (X-O) Console Game

A simple, functional implementation of the classic Tic-Tac-Toe (Noughts and Crosses) game, developed as a single-file C# console application. The game allows two human players to compete on a 3x3 grid until a winner is determined or the game ends in a draw.

## ✨ Features

* *Randomized Start:* Determines which player (Player 1 or Player 2) goes first using the ReadTurns method.
* *Role Assignment:* Allows players to select their roles ('X' or 'O') at the start of the game.
* *Interactive Grid:* Displays the current state of the 3x3 board in the console (DrawGrid).
* *Turn-Based Input:* Prompts the current player to enter the row and column number for their move (PlayTurn).
* *Win/Draw Detection:* Implements logic to check all rows, columns, and diagonals for a winning sequence (Check_Winner) and detects when the grid is full (IsGridFull).
* *Global State:* Uses static variables for the grid, player roles, and the winner to manage the game state easily within the single Program class.

## ⚙ Code Structure and Key Concepts

The entire game logic resides within the static members and methods of the Program class.

| Element | C# Concept | Description |
| :--- | :--- | :--- |
| Grid | char[,] (2D Array) | The 3x3 array representing the game board, initialized with empty spaces ' '. |
| Player1, Player2 | static char | Stores the assigned symbol ('X' or 'O') for each player. |
| StartGame() | Main Method | The core game loop orchestration: initializes roles, manages turns, and ends the game. |
| Check_Winner() | Game Logic | Contains the rules to check if the last move resulted in a win (horizontal, vertical, or diagonal). |
| IsGridFull() | Game Logic | Checks if all cells on the board are occupied, signaling a draw. |

## 🚀 How to Compile and Run

This is a standard C# console application project.

1.  *Save the Code:* Save the provided C# code into a file named Program.cs inside a new console project folder (or directly in a C# environment).
2.  *Compile:* Compile the project using the C# compiler (e.g., csc Program.cs on Windows, or dotnet build within a project).
3.  *Run:* Execute the compiled program from your terminal:
    bash
    dotnet run
    # OR
    ./X_O_Game.exe 
    

### Example Gameplay Flow

1.  *Turn Determined:* "Palyer 2 Will Play First" (randomly selected).
2.  *Roles Chosen:* Player 2 chooses 'X', so Player 1 is assigned 'O'.
3.  *Game Loop:* The current player is prompted to enter Row and Column numbers (e.g., 2 and 1).
4.  *Grid Update:* The move is registered, and the DrawGrid displays the updated board until a win or draw is declared.
