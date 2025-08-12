using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class TrueFalseQuestion : Question

    {
        public TrueFalseQuestion(string header, string body, int mark)
           : base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
        }

        public override void Display()
        {
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine("1- True");
            Console.WriteLine("2- False");
        }
    }
}
