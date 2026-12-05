using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Xml.Linq;
using static System.Console;


namespace Homework;

class MainException : Exception
{
    public object GetMessage;
}




class TaskCountLimitException : Exception
{
    public int TaskCountLimit { get; set; }
    public TaskCountLimitException(int taskCountLimit)
    {
        TaskCountLimit = taskCountLimit;
    }

    public void Print()
    {
        WriteLine("Превышено максимальное количество задач, равное {taskCountLimit}");
    }
}




class TaskLengthLimitException : Exception
{
    public int TaskLengthLimit { get; set; }
    public int TaskLength { get; set; }
    public TaskLengthLimitException(int taskLength, int taskLengthLimit)
    {
        TaskLengthLimit = taskLengthLimit;
        TaskLength = taskLength;
    }

    public void Print()
    {
        WriteLine("Длина задачи '{taskLength}' превышает максимальное значение {taskLengthLimit}");
    }
}




class DuplicateTaskException : Exception
{
    public int Task { get; set; }
    public DuplicateTaskException(int task)
    {
        Task = task;
    }

    public void Print()
    {
        WriteLine("Задача '{task}' уже существует");
    }
}






class Menu
{
    private static string? name;
    static string? task;
    static List<string> ToDoList = [];




    public int ParseAndValidateInt(string? str, int min, int max)   //приводит строку к int и проверяет на диапазон min..max
    {
        if (int.TryParse(str, out int result))
        {
            throw new ArgumentException($"Не удалось привести строку '{str}' к целому числу");
        }

        if (result < min || result > max)
        {
            throw new ArgumentException($"Значение '{result}' должно находиться в диапазаоне от {min} до {max}");
        }
        return result;

    }



    public static void ValidateString(string? str)   //проверяет, что строка не равна null и имеет символы кроме пробела
    {
        if (string.IsNullOrWhiteSpace(str))
        {
            throw new ArgumentException("Строка не может быть null, пустой или состоять из пробелов");
        }
        
    }









    static void Main(string[] args)
    {
        try
        {
            WriteLine("Введите максимально допустимое количество задач:");
            int taskCountLimit = Console.Read();
            if (taskCountLimit < 1 && taskCountLimit > 100)
            {
                throw new ArgumentException("Неверное число, введите от 1 до 100");
            }

            WriteLine("Введите максимально допустимую длину задачи:");
            int taskLengthLimit = Console.Read();
            if (taskLengthLimit < 1 && taskLengthLimit > 100)
            {
                throw new ArgumentException("Неверное число, введите от 1 до 100");
            }



            WriteLine("Приветствую! Что Вы хотели бы сделать? Доступные команды:");
            WriteLine(@"/start, /help, /info, /addtask, /showtasks, /removetask, /exit");
            while (true)
            {
                WriteLine("Жду вашу команду: ");
                string? UserCommand = Console.ReadLine();

                if (UserCommand == "/start")
                    CommandStart();
                else if (UserCommand == "/help")
                    CommandHelp();
                else if (UserCommand == "/info")
                    CommandInfo();
                else if (UserCommand == "/addtask")
                    CommandAddTask();
                else if (UserCommand == "/showtasks")
                    CommandShowTasks();
                else if (UserCommand == "/removetask")
                    CommandRemoveTask();
                else if (UserCommand == "/exit")
                    break;
                else
                    WriteLine("Попробуйте еще раз");
            }
        }
        catch (ArgumentException)
        {
            WriteLine("Неверное число, введите от 1 до 100");
        }
        catch (TaskCountLimitException)
        {
            WriteLine("Превышено максимальное количество задач, равное {taskCountLimit}");
        }
        catch (TaskLengthLimitException)
        {
            WriteLine("Длина задачи '{taskLength}' превышает максимальное значение {taskLengthLimit}");
        }
        catch (DuplicateTaskException)
        {
            WriteLine("Задача '{task}' уже существует");
        }
        catch (MainException ex)
        {
            WriteLine("Произошла непредвиденная ошибка:");
            WriteLine($"Тип: {ex.GetType().FullName}");
            WriteLine($"Сообщение: {ex.GetMessage}");
            WriteLine($"Стек вызовов: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                WriteLine("Внутреннее исключение: {ex.InnerException.GetType().Name}):{ex.InnerException.Message}");
            }
        }
    }

    
    public static void CommandStart()
    {
        WriteLine("Введите Ваше имя: ");
        string? name = Console.ReadLine();
        WriteLine($"Добро пожаловать, {name}!");
        CheckCommandPlusEcho(name);
    }
        
    public static void CheckCommandPlusEcho(string name)
    {        
        while (true)
        {
            WriteLine($"Жду вашу команду, {name}: ");
            string? UserCommand = Console.ReadLine();
            
            if (UserCommand == "/start")
                CommandStart();
            else if (UserCommand.StartsWith("/echo"))
                WriteLine(UserCommand["/echo".Length..].Trim());
            else if (UserCommand == "/help")
                CommandHelpWithEcho();
            else if (UserCommand == "/info")
                CommandInfo();
            else if (UserCommand == "/addtask")
                CommandAddTask();
            else if (UserCommand == "/showtasks")
                CommandShowTasks();
            else if (UserCommand == "/removetask")
                CommandRemoveTask();
            else if (UserCommand == "/exit")
                break;
            else
                WriteLine("Попробуйте еще раз");
        }
    }
    
    public static void CommandHelp()
    {
        WriteLine("Как пользоваться программой: ");
        WriteLine("/start - запрос Вашего имени");
        WriteLine("/info - предоставляет информацию о версии программы и дате её создания");
        WriteLine("/addtask - добавление задачи в список");
        WriteLine("/showtasks - отображение списка актуальных задач");
        WriteLine("/removetask - удаление задачи по номеру в списке");
        WriteLine("/exit - для выхода из программы");
    }
    
    public static void CommandHelpWithEcho()
    {
        WriteLine("Как пользоваться программой: ");
        WriteLine("/start - запрос Вашего имени");
        WriteLine("/info - предоставляет информацию о версии программы и дате её создания");
        WriteLine("/echo - при вводе этой команды с аргументом программа возвращает введенный текст");
        WriteLine("/addtask - добавление задачи в список");
        WriteLine("/showtasks - отображение списка всех добавленных задач");
        WriteLine("/removetask - удаление задачи по номеру в списке");
        WriteLine("/exit - для выхода из программы");
    }
    
    public static void CommandInfo()
    {
        WriteLine("Версия программы: V не знаю уже какая, дата создания 5.12.2026");
    }
    
    public static void CommandAddTask()
    {
        int taskCountLimit;
        int taskLength;
        int taskLengthLimit;
        
        
        WriteLine("Пожалуйста, введите описание задачи:");    //запрос на добавление.
        while (true)                                          //чтоб через Enter вводить сразу несколько задач
        {
            String? task = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(task))              //выход при нажатии Enter
            {
                return;
            }
            ToDoList.Add(task);


            taskCountLimit = ToDoList.Count;
            if (taskCountLimit > 100)
            {
                throw new TaskCountLimitException(taskCountLimit); 
            }


            //if ?????????
            //{
            //    throw new TaskLengthLimitException(taskLength, taskLengthLimit);
            //}

            //if ????????
            //{
            //    throw new DuplicateTaskException(task);
            //}

            WriteLine($"Задача ''{task}'' добавлена. Введите новую задачу или нажмите Enter для завершения:");

        }
        
    }
    
    public static void CommandShowTasks()
    {
        if (ToDoList.Count == 0)
        {
            WriteLine("Список задач пуст");
        }
        else
        {
            WriteLine("Вот ваш список задач:");
        }
        for (int i = 0; i < ToDoList.Count; i++)
        {
            WriteLine($"{i + 1}. {ToDoList[i]}");
        }
    }
    
    public static void CommandRemoveTask()
        {
        WriteLine("Напоминаем, что вы запланировали.");         //вывод акутального списка задач, чтобы видеть номера
        CommandShowTasks();
        
        WriteLine("Введите номер задачи для удаления:");    //запрос на удаление.
        while (true)                                                //чтоб не писать для каждой задачи addtask, можно через Enter вводить сразу несколько
        {
            String? task = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(task))                   //выход при нажатии Enter
            {
                break;
            }
            
            int.TryParse(task, out int TaskPosition);              //уточняем, что номер позиции на 1 больше, чем индекс
            int IndexToRemove = TaskPosition - 1;
            
            if (IndexToRemove >= 0 && IndexToRemove < ToDoList.Count)
            {
                string removedTask = ToDoList[IndexToRemove];
                ToDoList.RemoveAt(IndexToRemove);
                WriteLine($"Задача ''{removedTask}'' удалена. Введите еще одну задачу или нажмите Enter для завершения:");
            }
            else
            {
                WriteLine("Пожалуйста, введите корректный номер из списка или нажмите Enter для завершения:");     //если введен левый номер или вообще буква
            }
        }
    }
}













