namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1 ----
                    Student student1 = new Student();
                    student1.Name = "Amina";
                    student1.Age = 20;
                    student1.Course = "Computing";

                    Student student2 = new Student();       // try new() here as well
                    student2.Name = "Ravi";
                    student2.Age = 21;
                    student2.Course = "Business";

                    Student.StudentCount = 2;               // accessed through the class, not an object

                    Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
                    Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
                    Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
                    Console.WriteLine();

                    // ---- Task 2 ----
                    Calculator calc = new Calculator();
                    calc.PrintWelcome();

                    int sum = calc.Add(7, 3);
                    Console.WriteLine($"Add(7, 3): {sum}");
                    Console.WriteLine($"Multiply(6, 4): {calc.Multiply(6, 4)}");
                    Console.WriteLine($"Multiply(6): {calc.Multiply(6)}");   // uses default num2 = 1
                    Console.WriteLine();

                    // ---- Task 3 ----
                    ParameterDemo demo = new ParameterDemo();

                    int score = 5;
                    demo.Increase(ref score);               // ref keyword required at the call
                    Console.WriteLine($"Score after Increase(ref): {score}");

                    demo.GetFullName(out string fullName);  // out keyword required at the call
                    Console.WriteLine($"Full name from out: {fullName}");

                    Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");
                    Console.WriteLine();
                    // ---- Task 4 ----
                    Player defaultPlayer = new Player();
                    Player configuredPlayer = new Player("Amina", 3, 100);

                    Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
                    Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
                    Console.WriteLine();




            // Add Task 1 to Task 6 here, in this order.
        }
    }
}
