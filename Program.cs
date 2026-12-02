using System;

class Program
{
    static string word;     
    static char[] hidden;  

    static bool TryGuessLetter(char letter)
    {
        bool found = false;
        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == letter)
            {
                hidden[i] = letter;
                found = true;
            }
        }
        return found;
    }

    static void DrawGallows(int mistakes)
    {
        if (mistakes == 1)
        {
            Console.WriteLine(@"



 _______");
        }
        else if (mistakes == 2)
        {
            Console.WriteLine(@"
  |
  |
  |
  |
 _|_____");
        }
        else if (mistakes == 3)
        {
            Console.WriteLine(@"
  _____
  |
  |
  |
 _|_____");
        }
        else if (mistakes == 4)
        {
            Console.WriteLine(@"
  _____
  |   |
  |
  |
 _|_____");
        }
        else if (mistakes == 5)
        {
            Console.WriteLine(@"
  _____
  |   |
  |   O
  |
 _|_____");
        }
        else if (mistakes == 6)
        {
            Console.WriteLine(@"
  _____
  |   |
  |   O
  |  /|\
 _|_____");
        }
        else
        {
            Console.WriteLine(@"
  _____
  |   |
  |   O
  |  /|\
 _|_ / \_");
        }
    }

    static void Main()
    {
        string[] words = { "cat", "house", "apple", "keyboard", "programming",
                           "computer", "window", "river", "sun", "elephant" };
        Random rnd = new Random();
        word = words[rnd.Next(words.Length)];

        hidden = new char[word.Length];
        for (int i = 0; i < hidden.Length; i++)
        {
            hidden[i] = '_';
        }

        int mistakes = 0;

        while (mistakes < 7 && new string(hidden) != word)
        {
            Console.WriteLine();
            Console.WriteLine(new string(hidden));
            Console.Write("Введите букву: ");
            string input = Console.ReadLine();

            if (input == "")
            {
                continue;
            }

            char letter = char.ToLower(input[0]);

            if (!TryGuessLetter(letter))
            {
                mistakes++;
                Console.WriteLine("Такой буквы нет! Ошибок: " + mistakes + " из 7");
                DrawGallows(mistakes);
            }
        }

        Console.WriteLine();
        if (mistakes == 7)
        {
            Console.WriteLine("Вы проиграли! Слово было: " + word);
        }
        else
        {
            Console.WriteLine("Победа! Слово: " + word);
        }
    }
}
