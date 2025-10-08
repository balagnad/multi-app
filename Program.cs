using System;
using static System.Array;
using static System.Console;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milestone1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do {
                WriteLine("1 - Hello, World!");
                WriteLine("2 - Integer Divider");
                WriteLine("3 - Word Sorter");
                WriteLine("4 - Hello, Files!");
                WriteLine("5 - Exit");

                int.TryParse(ReadLine(), out choice);

                switch (choice) {
                    case 1: //get the user's name and print "hello world" greeting
                        String name;
                        WriteLine("What is your name?");
                        name = ReadLine();
                        WriteLine("Hello, " + name + "!");
                        break;
                    case 2: //get two integers from user, divide with remainder
                        int a, b;
                        WriteLine("Enter an integer:");
                        int.TryParse(ReadLine(), out a);
                        WriteLine("Enter a second integer:");
                        int.TryParse(ReadLine(), out b);
                        WriteLine(a + " / " + b + " = " + a / b + " with remainder " + a % b);
                        break;
                    case 3: //get words from user, add to array and print in alphabetical order
                        String w;
                        char more;
                        String[] words = new string[0];
                        do {
                            WriteLine("Enter a word:");
                            w = ReadLine();
                            Array.Resize<string>(ref words, words.Length+1);
                            words[words.Length - 1] = w;
                            WriteLine("Enter another word? (y/n)");
                            char.TryParse(ReadLine(), out more);
                        } while (more == 'y' || more == 'Y');
                        Array.Sort(words);
                        Array.ForEach(words, WriteLine);
                        break;
                    case 4: //search user's home directory for name.txt file and read "hello <name>" message
                        string homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                        string nameFile = "name.txt";
                        SearchOption searchOption = SearchOption.TopDirectoryOnly;
                        string[] foundFiles = Directory.GetFiles(homeDirectory, nameFile, searchOption);

                        if (foundFiles.Length > 0)
                        {
                            foreach (string filePath in foundFiles)
                            {
                                string fileContent = File.ReadAllText(filePath);
                                WriteLine("Hello, " + fileContent + "!");
                            }
                        }
                        else //ask user's name and create file
                        {
                            WriteLine($"File '{nameFile}' not found in the home directory.");
                            WriteLine("What is your name?");
                            string yourName = ReadLine();
                            string filePath = Path.Combine(homeDirectory, nameFile);
                            File.WriteAllText(filePath, yourName);
                        }
                            break;
                    case 5: //exit
                        break;
                    default: //validate user's menu selection
                        WriteLine("Invalid choice. Please make a selection from the menu.");
                        break;
                }
            } while (choice != 5);

        }
    }
}
