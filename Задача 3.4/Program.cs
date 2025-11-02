
Console.Write("Введите количество школьников: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите количество яблок: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = y / x;
double r = Math.Round(o, 2);
double p = Math.Round(o, 0);
double u;
u = r - p;
double e = Math.Round(u, 2);

Console.WriteLine($"каждому школьнику досталось по {p} яблок. В корзине осталось {e} яблок.");