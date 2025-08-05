namespace Assignment_5._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter A Word: ");
            string word = Console.ReadLine();
            int wordLength = word.Length;
            
            Console.WriteLine(isPalindrome(word, wordLength));
        }
        static bool isPalindrome(string Word, int Length)
        {
            if (Length <= 1)
            {
                return true;
            }
            else
            {
                if (Word[0] == Word[Word.Length-1])
                {
                    string newWord = Word.Substring(1,Word.Length-2);
                    return isPalindrome(newWord, newWord.Length);
                }
                else 
                    return false;
            }

        } 
    }   
}
