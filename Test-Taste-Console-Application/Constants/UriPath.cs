namespace Test_Taste_Console_Application.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters =
            BodiesUri + "?data=id,semimajorAxis,moons,moon,rel&filter[]=isPlanet,neq,false";

        public const string GetAllMoonsWithMassQueryParameters = BodiesUri +
                                               "?data=id,bodyType,mass,massValue,massExponent,avgTemp&filter[]=bodyType,eq,Moon";

        public const string MoonBodyType = "Moon";

        public const string GetMoonByIdQueryParameters = BodiesUri + "/";
    }
}
