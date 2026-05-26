using System.IO;
namespace xercise_2__Practice_with_Text_Files
{
    internal class Program
    {
       static void Main(string[] args)
        {
              StreamReader readFile = File.OpenText("Text1NotePad");
 
            try
            {
                String aMessage = readFile.ReadLine();

                while (aMessage != null) 
                {
                    Console.WriteLine(aMessage);
                    aMessage = readFile.ReadLine();
                }   
            }
            catch (Exception e)
            { 
                Console.WriteLine(e.Message);
            }
            finally
            {
                if (readFile != null) 
                {
                    readFile.Close();
                }
               
            }

        }
    }
}
