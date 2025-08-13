using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Demo_File_HandlingC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("following are the steps for inplementing file handling");
            // step 1: create a file
            // step 2: write to the file
            // step 3: read from the file
            string filePath = "demoFile.txt";

            // file path can be  defined using Path.Combine method
            // For example, if you want to create the file in the current directory:

            // string filePath = Path.Combine(Environment.CurrentDirectory, "demoFile.txt");
            //string folderPath="C:\\Users\\Public\\Documents";
            try
            {
                // writing to a file
                File.WriteAllText(filePath, "Hello, this is a demo file for file handling in C#.");
                Console.WriteLine("File created and written successfully.");

                //reading from a file
                string content = File.ReadAllText(filePath);
                Console.WriteLine("Content of the file:" + content);

                // appending to a file
                Console.WriteLine("Appending to the file...");

                File.AppendAllText(filePath, "\nThis is an appended line.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
    }
}
