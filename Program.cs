using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        string raven = @"C:\Users\andre\OneDrive\lab3.2-cypherAndre\TheRaven.txt";
        string encrypted = @"C:\Users\andre\OneDrive\lab3.2-cypherAndre\Encrypted.txt";
        string decrypted = @"C:\Users\andre\OneDrive\lab3.2-cypherAndre\Decrypted.txt";

        char xRaven = ' ';
        char xEncrypted = ' ';

        //Raven
        try
        {
            using (StreamReader reader = new StreamReader(raven))
            {
                Dictionary<char, int> ravenCount = new Dictionary<char, int>();
                for (char c = 'A'; c <= 'Z'; c++)
                    ravenCount[c] = 0;
                for (char c = 'a'; c <= 'z'; c++)
                    ravenCount[c] = 0;

                while (reader.Peek() >= 0)
                {
                    char ch = (char)reader.Read();
                    if (ravenCount.ContainsKey(ch))
                        ravenCount[ch]++;
                }

                xRaven = ravenCount.OrderByDescending(kv => kv.Value).First().Key;
                int xRavenCount = ravenCount[xRaven];

                Console.WriteLine("The most occuring character is {0}, occuring {1} times.", xRaven, xRavenCount);
                reader.Close();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }

        //Encrypted
        try
        {
            using (StreamReader reader = new StreamReader(encrypted))
            {
                Dictionary<char, int> encryptedCount = new Dictionary<char, int>();
                for (char c = 'A'; c <= 'Z'; c++)
                    encryptedCount[c] = 0;
                for (char c = 'a'; c <= 'z'; c++)
                    encryptedCount[c] = 0;

                while (reader.Peek() >= 0)
                {
                    char ch = (char)reader.Read();
                    if (encryptedCount.ContainsKey(ch))
                        encryptedCount[ch]++;
                }

                xEncrypted = encryptedCount.OrderByDescending(kv => kv.Value).First().Key;
                int xEncryptedCount = encryptedCount[xEncrypted];

                Console.WriteLine("The most occuring character is {0}, occuring {1} times.", xEncrypted, xEncryptedCount);
                reader.Close();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.Message);
        }

        //Shift Factor
        int aciiRaven = xRaven;
        int acsiEncrypted = xEncrypted;
        int shiftFactor = acsiEncrypted - aciiRaven;
        Console.WriteLine("The shift factor is: " + shiftFactor);

        //Alphabet
        char[] alphabetUpper = new char[26];
        int index = 0;
        for (char c = 'A'; c <= 'Z'; c++)
        {
            alphabetUpper[index] = c;
            index++;
        }
        char[] alphabetLower = new char[26];
        index = 0;
        for (char c = 'a'; c <= 'z'; c++)
        {
            alphabetLower[index] = c;
            index++;
        }

        //Decryption
        using (StreamReader reader = new StreamReader(encrypted))
        using (StreamWriter writer = new StreamWriter(decrypted))
        {
            while (reader.Peek() >= 0)
            {
                char ch = (char)reader.Read();
                if (char.IsUpper(ch))
                {
                    for (int i = 0; i < alphabetUpper.Length; i++)
                    {
                        if (ch == alphabetUpper[i])
                        {
                            int firstIndex = i + shiftFactor;
                            int secondIndex = i - alphabetUpper.Length + shiftFactor;
                            if (firstIndex >= 0 && firstIndex < alphabetUpper.Length)
                            {
                                writer.Write(alphabetUpper[firstIndex]);
                                break;
                            }
                            else if (secondIndex >= 0 && secondIndex < alphabetUpper.Length)
                            {
                                writer.Write(alphabetUpper[secondIndex]);
                                break;
                            }
                        }
                    }
                }
                else if (char.IsLower(ch))
                {
                    for (int i = 0; i < alphabetLower.Length; i++)
                    {
                        if (ch == alphabetLower[i])
                        {
                            int firstIndex = i + shiftFactor;
                            int secondIndex = i - alphabetLower.Length + shiftFactor;
                            if (firstIndex >= 0 && firstIndex < alphabetLower.Length)
                            {
                                writer.Write(alphabetLower[firstIndex]);
                                break;
                            }
                            else if (secondIndex >= 0 && secondIndex < alphabetLower.Length)
                            {
                                writer.Write(alphabetLower[secondIndex]);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    writer.Write(ch);
                }
            }
            reader.Close();
            writer.Close();
        }
        Console.WriteLine("Display the file? (y/n)");
        string answer = Console.ReadLine();
        while (answer.ToLower() != "y" && answer.ToLower() != "n")
        {
            Console.WriteLine("Please enter y or n");
            answer = Console.ReadLine();
        }
        if (answer.ToLower() == "y")
        {
            using (StreamReader reader = new StreamReader(decrypted))
            {
                Console.WriteLine(reader.ReadToEnd());
            }
        }
        else if (answer.ToLower() == "n")
        {
            Environment.Exit(0);
        }
    }
}
