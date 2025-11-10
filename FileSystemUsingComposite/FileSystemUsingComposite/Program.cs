using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FileSystemUsingComposite
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var file = new File("Word.docx");
            var  folder = new Folder("Word Document");


            folder.Add(file);



            Console.ReadLine(); 

        }


        public interface IFileSystem { 
          void Display(int indent);
        }


        public class File : IFileSystem
        {

            public string Name { get; set; }

            public File(string name)
            {
                Name = name;
            }
            public void Display(int indent)
            {
               Console.WriteLine(new string(' ', indent) + "" + Name);
            }
        }

        public class Folder : IFileSystem
        {
            List<IFileSystem> _filesystem = new List<IFileSystem>();    
             private string Name;


            public Folder(string name)
            {
                Name = name;
            }
            public void Add(IFileSystem filesystem)
            {
                _filesystem.Add(filesystem);
            }

            public void Remove(IFileSystem filesystem)
            {
                _filesystem.Remove(filesystem);
            }
            public void Display(int indent)
            {
                Console.WriteLine(new string(' ', indent) + "" + Name);
                foreach (var filesystem in _filesystem)
                {
                    filesystem.Display(indent); 
                }
            }
        }


    }
}
