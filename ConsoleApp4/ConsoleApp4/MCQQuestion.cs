using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class MCQQuestion :Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] answers)
            : base(header, body, mark)
        {
            AnswerList = answers;
        }

        public override void Display()
        {
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Question: {Body}");
            for (int i = 0; i < AnswerList.Length; i++)
            {
                Console.WriteLine($"{i + 1}- {AnswerList[i].AnswerText}");
            }
        }
    }
}
