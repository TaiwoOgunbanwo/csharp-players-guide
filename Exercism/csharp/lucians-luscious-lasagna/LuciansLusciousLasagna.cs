class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }
    public int RemainingMinutesInOven(int x)
    {
        int minutesRemain = ExpectedMinutesInOven() - x;
        return minutesRemain;
    }
    public int PreparationTimeInMinutes(int y)
    {
        var prepTime = y * 2;
        return prepTime;
    }
    public int ElapsedTimeInMinutes(int z, int v)
    {
        var elapsedTime = PreparationTimeInMinutes(z) + v;
        return elapsedTime;
    }
}
