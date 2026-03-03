class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Введіть координату Х: ");
            double inputx = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Введіть координату Y: ");
            double inputy = Convert.ToDouble(Console.ReadLine());
            
            Vector vec = new Vector(inputx, inputy);
            
            Console.WriteLine("Дані обʼєкта");
            Console.WriteLine($"Вектор: ({vec.X}, {vec.Y})");
            
            double rad = vec.CalculateRadius();
            double anglerad = vec.CalculateAngle();
            
            double angleDeg = anglerad * (180.0 / Math.PI);
            
            Console.WriteLine("Полярні координати");
            Console.WriteLine($"Радіус (r): {rad:F3}");
            Console.WriteLine($"Кут (радіани): {anglerad:F3}");
            Console.WriteLine($"Кут (градуси): {angleDeg:F3}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}