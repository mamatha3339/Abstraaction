using Abstraaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraaction
{
    abstract class Abstractclass
    {
        public void start()
        {
            Console.WriteLine("startes the class");
        }
        public void resume()
        {
            Console.WriteLine("resumed the class");
        }
        public void Display()
        {
            Console.WriteLine("welcome");
        }
        public abstract void End();
    }
    class derivedclass:Abstractclass
    {
        public override void End()
        {
            Console.WriteLine("session has ended");
        }
    }
        
         
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Abstractclass obj = new derivedclass();
            obj.Display();
            obj.start();
            obj.resume();
            obj.End();
        }
    }

