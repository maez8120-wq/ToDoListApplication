using System;

class Program
{
    static void Main()
    {
        string[] taskListArray = new string[5];
        bool[] taskDone = new bool[5];
        int taskCounter = 0;

        while (true)
        {
            Console.Write("\n To-do List");
            Console.Write("\n What will you do?");

            Console.Write("\n [1] add new task");
            Console.Write("\n [2] view task");
            Console.Write("\n [3] change status");
            Console.Write("\n [4] Exit");

            Console.Write("\n Your choice: ");

            int userInput;
            if (!int.TryParse(Console.ReadLine(), out userInput))
            {
                Console.Write("\n Invalid input, try again");
            }

            switch (userInput)
            {
                case 1:
                    if (taskCounter < taskListArray.Length)
                    {
                        Console.Write("\n Enter your task: ");
                        string newtask = Console.ReadLine();
                        taskListArray[taskCounter] = newtask;
                        taskDone[taskCounter] = false;
                        taskCounter++;
                        Console.WriteLine("Task added!");
                    }
                    else
                    {
                        Console.Write("\n Task is full");
                    }
                    break;

                case 2:
                    Console.Write("\n your task are: ");
                    Console.Write("\n");
                    for (int i = 0; i < taskCounter; i++)
                    {
                        string status = taskDone[i] ? "[Done]" : "[Pending]";
                        Console.WriteLine($"{i + 1}. {taskListArray[i]} {status}");
                    }
                    break;
                
                case 3:
                    Console.Write("\n Enter task number to mark as done");
                    int taskNumber;
                    if (int.TryParse(Console.ReadLine(), out taskNumber) && taskNumber > 0 && taskNumber <= taskCounter)
                    {
                        taskDone[taskNumber - 1] = true;
                        Console.Write("\n task is mark done");
                    }
                    else
                    { 
                        Console.Write("\n Invalid task number");
                    }
                    break;

                case 4:
                    Console.Write("\n Goodbye");
                    return;

                default:
                    Console.Write("\n not in the choices \n");
                    break;
            }
        }


        

        

        
     

    }

  
}