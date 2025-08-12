using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject ExamSubject { get; set; }
        public Question[] Questions { get; set; }
        public string[] StudentAnswers { get; set; }

        public Exam(int time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            ExamSubject = subject;
            Questions = new Question[numberOfQuestions];
            StudentAnswers = new string[numberOfQuestions];
        }

        public abstract void ShowExam();
    }
}
