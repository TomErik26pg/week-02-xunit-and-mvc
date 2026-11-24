using SpaceAcademy;

var testParams = new List<(int Crew, int Days, int Expected)>
{
    (3, 4, 24),
    (0, 4, 0),
    (3, 0, 0),
    (1, 1, 2),
    (20, 30, 1200)
};

foreach (var test in testParams)
{
    int actual = FuelCalculator.Calculate(test.Crew, test.Days);

    Console.WriteLine($"Forventet: {test.Expected}. Faktisk: {actual}");    
}