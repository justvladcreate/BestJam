namespace BestJam.Game.Knowledge
{
    /// <summary>
    /// Author-only truth. None of these facts are visible to the detective
    /// until an explicit FinalReveal event.
    /// </summary>
    public static class KnowledgeSeed
    {
        public const string ElenaKilledAndrey = "world_elena_killed_andrey";
        public const string NinaIsAndreyDaughter = "world_nina_is_andrey_daughter";
        public const string ElenaKnowsNinaParentage = "world_elena_knows_nina_parentage";
        public const string AndreyIsVictorActor = "world_andrey_is_victor_actor";
        public const string GlebPavelAreActors = "world_gleb_pavel_are_actors";
        public const string Case71IsReal = "world_71_is_real_case";

        public const string FilmVictorIsCharacter = "film_victor_is_character";
        public const string FilmElenaPlaysWife = "film_elena_plays_wife";
        public const string FilmNinaHousekeeperOnly = "film_nina_housekeeper_only";
        public const string FilmGlebBrotherRole = "film_gleb_brother_role";
        public const string FilmPavelPartnerRole = "film_pavel_partner_role";

        public static void Seed(KnowledgeState knowledge)
        {
            knowledge.SeedWorldTruth(ElenaKilledAndrey, "author");
            knowledge.SeedWorldTruth(NinaIsAndreyDaughter, "author");
            knowledge.SeedWorldTruth(ElenaKnowsNinaParentage, "author");
            knowledge.SeedWorldTruth(AndreyIsVictorActor, "author");
            knowledge.SeedWorldTruth(GlebPavelAreActors, "author");
            knowledge.SeedWorldTruth(Case71IsReal, "author");

            knowledge.SeedFilmScriptTruth(FilmVictorIsCharacter, "script");
            knowledge.SeedFilmScriptTruth(FilmElenaPlaysWife, "script");
            knowledge.SeedFilmScriptTruth(FilmNinaHousekeeperOnly, "script");
            knowledge.SeedFilmScriptTruth(FilmGlebBrotherRole, "script");
            knowledge.SeedFilmScriptTruth(FilmPavelPartnerRole, "script");
        }
    }
}
