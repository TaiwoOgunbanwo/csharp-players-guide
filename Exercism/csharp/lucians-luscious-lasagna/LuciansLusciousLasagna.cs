class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }
    public int RemainingMinutesInOven(int numberOfMinutes)
    {
        int minutesRemain = ExpectedMinutesInOven() - numberOfMinutes;
        return minutesRemain;
    }
    public int PreparationTimeInMinutes(int numberOfLayers)
    {
        var prepTime = numberOfLayers * 2;
        return prepTime;
    }
    public int ElapsedTimeInMinutes(int numLayers, int duration)
    {
        var elapsedTime = PreparationTimeInMinutes(numLayers) + duration;
        return elapsedTime;
    }
}
