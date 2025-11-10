using System.Net.Security;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string word = "";

            Console.Write("Enter a word to encrypt: ");
            word = Console.ReadLine()!;

            string encryption = Encrypt(word);

            Console.WriteLine(encryption);

            Console.WriteLine("This is your word again");

            Console.WriteLine(Decrypt(encryption));

        }

        public static string Encrypt(string word)
        {
            Random numberAmount = new Random();
            string wordToEncrypt = "ghost";
            string encrytedWord = "";

            for (int i = 0; i < wordToEncrypt.Length + 1; i++)
            {
                for (int j = 0; j < numberAmount.Next(1, 10000000); j++)
                {
                    encrytedWord += numberAmount.Next(0, 10).ToString();
                }
                if (i < wordToEncrypt.Length)
                {
                    encrytedWord += "9";
                }
            }

            return encrytedWord;
        }

        public static string Decrypt(string encryption)
        {
            string newWord = "";
            int wordsAdded = 0;

            for (int i = 0; i < encryption.Length; i++)
            {
                if (encryption[i] / 9 == 1 && (wordsAdded < encryption.Length))
                {
                    newWord += encryption[wordsAdded];
                    wordsAdded++;
                }
            }

            return newWord;
        }
    }
}
