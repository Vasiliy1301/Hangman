namespace Hangman;

public class Program
{
string[] word =
{
    "cat", "book", "tree", "smile", "river", "pencil", "window", "journey", "freedom", "umbrella",
    "computer", "elephant", "sunshine", "mountain", "treasure", "butterfly", "knowledge", "adventure",
    "television", "imagination"
};

Random randomWord = new();
string hiddenWord = word[randomWord.Next(word.Length)];

string usedLetters = String.Empty;
int numberOfAttempts = 6;
char[] showWordsInConsole = new string('_', hiddenWord.Length).ToCharArray();

Console.WriteLine($"\n===== Welcome to the Hangman game. Try to guess the word =====");
Console.WriteLine($"\nThe number of letters in the word is: {hiddenWord.Length}");
Console.WriteLine($"Number of possible incorrect attempts: {numberOfAttempts}");

while (numberOfAttempts > 0)
{
    Console.WriteLine("\nWord: " + new string(showWordsInConsole));
    Console.Write("\nEnter your letter: ");
    char userInput = char.ToLower(Console.ReadKey().KeyChar);

    if (usedLetters.Contains(userInput))
    {
        Console.Clear();
        Console.WriteLine("\nYou have already entered this letter.");
        continue;
    }

    usedLetters += userInput;

    string letterPosition = String.Empty;
    for (int i = 0; i < hiddenWord.Length; i++)
    {
        if (userInput == hiddenWord[i])
        {
            if (letterPosition.Length > 0)
            {
                letterPosition += ",";
            }

            showWordsInConsole[i] = userInput;
            letterPosition += (i + 1);
        }
    }

    if (letterPosition.Length > 0)
    {
        Console.Clear();
        Console.WriteLine($"\nThis letter is in the word! Its position is: {letterPosition}");
    }
    else
    {
        Console.Clear();
        numberOfAttempts--;
        Console.WriteLine($"\nThat letter isn't in the word! Remaining attempts: {numberOfAttempts}");
    }

    bool lettersAreGuessed = true;
    for (int i = 0; i < hiddenWord.Length; i++)
    {
        if (!usedLetters.Contains(hiddenWord[i]))
        {
            lettersAreGuessed = false;
            break;
        }
    }

    if (lettersAreGuessed)
    {
        Console.Clear();
        Console.WriteLine(
            $"\nCongratulations, you've guessed the word! The code word is: {hiddenWord}.\nThanks for playing.");
        return;
    }
}

Console.Clear();
Console.WriteLine($"You lost. The word was: {hiddenWord}. Try again.");
}