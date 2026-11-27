namespace SpaceAcademy;

public static class LaunchPrice
{
    public static int Calculate(int numPassengers, bool isPriorityBoarding)
    {
        int totalCost = numPassengers * 100;

        if (isPriorityBoarding)
        {
            totalCost += numPassengers * 20;
        }

        return totalCost;

        /* alternativt fordi jeg liker ternary
        int pricePerPassenger = isPriorityBoarding ? 120 : 100;
        return numPassenger * pricePerPassenger;
        */
    }
}
