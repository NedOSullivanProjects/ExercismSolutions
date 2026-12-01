class Lasagna
{
    // TODO: define the 'ExpectedMinutesInOven()' method
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int time_in_oven)
    {
        return Math.Max(40-time_in_oven, 0);
    }
    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int num_layers)
    {
        return(num_layers * 2);
    }
    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int num_layers, int time_in_oven)
    {
        return(num_layers * 2 + time_in_oven);
    }
}
