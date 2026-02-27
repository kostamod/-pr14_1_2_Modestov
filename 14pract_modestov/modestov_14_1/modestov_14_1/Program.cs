Console.WriteLine("введите значение n");
try
{
    int n = int.Parse(Console.ReadLine());

    string rez = "";
    Stack<int> stack = new Stack<int>(n);
    for (int i = 1; i <= n; i++)
    {
        stack.Push(i);
    }
    Console.WriteLine($" n = {n}");
    Console.WriteLine($" верхний элемент  = {stack.Peek()}");
    Console.WriteLine($" размерность стека  = {stack.Count()}");

    for (int i = 1; i <= n; i++)
    {
        rez = rez + $" {stack.Pop()} ";
    }

    Console.WriteLine($" Содержимое стека   = {rez}");
    Console.WriteLine($" размерность стека (new)  = {stack.Count()}");
}
catch
{
    Console.WriteLine(" ошибка ввода");
}