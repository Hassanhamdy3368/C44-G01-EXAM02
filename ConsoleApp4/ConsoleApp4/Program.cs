using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose Exam Type:");
            Console.WriteLine("1 - Final Exam");
            Console.WriteLine("2 - Practical Exam");

            string examType = "";
            while (true)
            {
                Console.Write("Enter choice (1 or 2): ");
                examType = Console.ReadLine()?.Trim();

                if (examType == "1" || examType == "2")
                    break;

                Console.WriteLine("Invalid choice, try again.");
            }
            Console.Clear();

            int examTime = 0;
            while (true)
            {
                Console.Write("Enter exam time in minutes: ");
                if (int.TryParse(Console.ReadLine(), out examTime) && examTime > 0)
                    break;
                else
                    Console.WriteLine("Invalid input, enter a positive number.");
            }

            Console.Clear();

            int numberOfQuestions = 0;
            while (true)
            {
                Console.Write("Enter number of questions: ");
                if (int.TryParse(Console.ReadLine(), out numberOfQuestions) && numberOfQuestions > 0)
                    break;
                else
                    Console.WriteLine("Invalid input, enter a positive number.");
            }

            Subject subject = new Subject(1, "Sample Subject");

            Question[] questions = new Question[numberOfQuestions];

            for (int i = 0; i < numberOfQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"Enter data for Question {i + 1}");

                string questionType = "1"; 
                if (examType == "1") 
                {
                    while (true)
                    {
                        Console.WriteLine("Choose question type:");
                        Console.WriteLine("1 - MCQ");
                        Console.WriteLine("2 - True / False");
                        Console.Write("Enter choice (1 or 2): ");
                        questionType = Console.ReadLine()?.Trim();

                        if (questionType == "1" || questionType == "2")
                            break;
                        else
                            Console.WriteLine("Invalid choice, try again.");
                    }
                }
                else
                {
                    questionType = "1";
                }

                Console.Write("Enter question header: ");
                string header = Console.ReadLine();

                Console.Write("Enter question body: ");
                string body = Console.ReadLine();

                int mark = 0;
                while (true)
                {
                    Console.Write("Enter question mark: ");
                    if (int.TryParse(Console.ReadLine(), out mark) && mark > 0)
                        break;
                    else
                        Console.WriteLine("Invalid input, enter a positive number.");
                }

                if (questionType == "1") 
                {
                    Answer[] answers = new Answer[3];
                    for (int a = 0; a < 3; a++)
                    {
                        Console.Write($"Enter answer {a + 1} text: ");
                        string ansText = Console.ReadLine();
                        answers[a] = new Answer(a + 1, ansText);
                    }
                    int correctIndex = 0;
                    while (true)
                    {
                        Console.Write("Enter number of correct answer (1-3): ");
                        if (int.TryParse(Console.ReadLine(), out correctIndex) && correctIndex >= 1 && correctIndex <= 3)
                            break;
                        else
                            Console.WriteLine("Invalid input, enter number between 1 and 3.");
                    }

                    var mcq = new MCQQuestion(header, body, mark, answers);
                    mcq.RightAnswer = answers[correctIndex - 1];
                    questions[i] = mcq;
                }
                else if (questionType == "2")
                {
                    var tfq = new TrueFalseQuestion(header, body, mark);

                    while (true)
                    {
                        Console.Write("Enter correct answer (True/False): ");
                        string correctTF = Console.ReadLine()?.Trim().ToLower();

                        if (correctTF == "true")
                        {
                            tfq.RightAnswer = new Answer(1, "True");
                            break;
                        }
                        else if (correctTF == "false")
                        {
                            tfq.RightAnswer = new Answer(2, "False");
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input, enter 'True' or 'False'.");
                        }
                    }

                    questions[i] = tfq;
                }
            }

            Exam exam = null;
            if (examType == "1")
                exam = new FinalExam(examTime, numberOfQuestions, subject);
            else
                exam = new PracticalExam(examTime, numberOfQuestions, subject);

            exam.Questions = questions;
            subject.CreateExam(exam);

            Console.Clear();

            Console.WriteLine("Starting the exam...");
            exam.ShowExam();

            Console.WriteLine("\nThank you for using the Examination System.");
            Console.ReadLine();
        }


    }

    }

