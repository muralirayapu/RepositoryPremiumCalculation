namespace MemberPremiumCalculation.MockApi
{
    public static class OccupationApiStub
    {
        public static Dictionary<string, string> Occupations = new()
    {
        { "Cleaner", "Light Manual" },
        { "Doctor", "Professional" },
        { "Author", "White Collar" },
        { "Farmer", "Heavy Manual" },
        { "Mechanic", "Heavy Manual" },
        { "Florist", "Light Manual" },
        { "Other", "Heavy Manual" }
    };

        public static Dictionary<string, decimal> RatingFactors = new()
    {
        { "Professional", 1.5m },
        { "White Collar", 2.25m },
        { "Light Manual", 11.50m },
        { "Heavy Manual", 31.75m }
    };

        public static decimal? GetFactorByOccupation(string occupation)
        {
            if (!Occupations.ContainsKey(occupation)) return null;

            string rating = Occupations[occupation];
            return RatingFactors[rating];
        }
    }

}
