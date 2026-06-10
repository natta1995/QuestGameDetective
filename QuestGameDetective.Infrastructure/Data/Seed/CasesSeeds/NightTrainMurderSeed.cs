using QuestGameDetective.Domain.Entities;

namespace QuestGameDetective.Infrastructure.Data.Seed.CaseSeeds
{
    public static class NightTrainMurderSeed
    {
        public static readonly Guid CaseId =
            Guid.Parse("22222222-2222-2222-2222-222222222222");

        public static readonly MurderCase Case = new()
        {
            Id = CaseId,

            Title = "Mysteriet på nattåget till Edinburgh",

            Level = "Lätt",

            ShortSummary =
                "En man återfinns död i en tågkupé under nattresan mellan London och Edinburgh.",

            Victim = "Arthur Miller",

            VictimAge = "43 år",

            VictimJob = "Butiksbiträde i bokhandel",

            VictimLifeSituation =
                "Levde ensam i en mindre enrummare utanför London. Hade få nära relationer och mycket begränsad ekonomi.",

            VictimImg = "NightTrainMurder-VictimImg.png",

            CrimeSceneImg = "NightTrainMurder-CrimeScenImg.png",

            CrimeSceneImgText =
                "Brottsplatsfotografi – Förstaklasskupén",

            ClueImg = "NightTrainMurder-ClueOneImg.png",

            ClueImgText =
                "Innehållet i offrets väska",

            SecondClueImg = "NightTrainMurder-ClueTwoImg.png",

            SecondClueImgText =
                "Medicinsk handling hittas på offrets köksbord",

            Place =
                "Brottet ägde rum i förstaklasskupé på ett rörandes nattåg.",

            CauseOfDeath =
                "Andningsstillestånd orsakat av en kraftig överdos av morfinbaserat medel.",

            Weapon =
                "Injektionsspruta återfunnen på golvet i kupen (se brottsplatsbild).",

            CrimeSceneDescription =
                "Arthur Miller påträffades död strax före gryningen av konduktören under nattågets färd mot Edinburgh.\n" +

                "Kupédörren hade varit låst från insidan större delen av natten och inga vittnen hade sett någon lämna eller beträda kupén efter att tåget lämnat London.\n" +

                "Endast tre andra personer befann sig i förstaklasskupén under resan.\n" +

                "Offret satt tillbakalutad i sin sittplats och såg vid första anblick ut att ha somnat. Först när konduktören försökte väcka mannen upptäcktes att han var avliden.\n" +

                "En mindre injektionsspruta återfanns i samband med detta på golvet. På offrets högra arm kunde dessutom ett mindre stickmärke observeras.\n" +

                "Trots den ovanliga situationen återfanns inga tydliga tecken på kamp eller våld inne i kupén.\n" +

                "Flera passagerare uppgav däremot att offret under kvällen luktat kraftigt av alkohol och verkat ovanligt avslappnad trots sin enkla klädsel och det dyra resesällskapet.",

            SolutionText =
                "Arthur Miller mördades inte av någon av de övriga passagerarna. Mannen tog sitt eget liv någon gång under natten.\n" +

                "Utredningen tog en avgörande vändning när polisens läkare kunde koppla den återfunna sprutan till ett kraftigt morfinbaserat läkemedel.\n" +

                "Vid vidare undersökning framkom att Arthur Miller endast två veckor tidigare diagnostiserats med en dödlig sjukdom och enligt läkarna hade mycket kort tid kvar att leva.\n" +

                "I offrets bagage återfanns både medicinska dokument och smärtstillande preparat utskrivna i hans eget namn.\n" +

                "Arthur Miller var dessutom känd av sin arbetsgivare som en stor beundrare av kriminalromaner och verkliga mordutredningar.\n" +

                "Polisen drog därför slutsatsen att mannen medvetet iscensatt sin egen död som ett till synes omöjligt mord ombord på nattåget.\n" +

                "Efter att de övriga passagerarna somnat injicerade han själv läkemedlet, dolde sprutan under sätet och inväntade därefter döden.",

            SolutionClues =

            "• En medicinsk spruta återfanns på golvet intill offret.\n" +

            "• Ett läkarintyg återfanns bland offrets tillhörigheter som visade att han led av obotlig cancer.\n" +

            "• Offret reste ensam i en förstaklasskupé trots att han vid första anblick verkade vara en man med mycket begränsade tillgångar.\n" +

            "• På fotografiet av offrets resväska syns endast ett fåtal ägodelar: en dyr flaska whisky, flera kriminalromaner, mediciner samt ett mycket litet antal mynt.\n" +

            "• Väskan var ovanligt sparsamt packad för en längre resa.",

            KillerIndex = 4
        };

        public static readonly Suspect[] Suspects =
        {
            new Suspect
            {
                Id = Guid.Parse("bbbbbbbb-1111-1111-1111-111111111111"),

                MurderCaseId = CaseId,

                Name = "Lady Eleanor Winchester",

                Age = "58 år",

                Job = "Överklassdam",

                LifeSituation =
                    "Tillhör en gammal aristokratisk familj och reser regelbundet mellan London och Edinburgh för att besöka släktingar.",

                Role = "Passagerare i kupén",

                SuspectImg = "NightTrainMurder-SuspectOneImg.png",

                Statement =
      

                    "Jag reste till Edinburgh med min jungfru för att besöka min syster. En resa jag gör några gånger om året.\n" +
                    "Den döde mannen? Jag har aldrig sätt honom innan. Men det må jag säga, när man köper en förstaklasskupe och får sitta med en alkoliserad slusk! \n" +
                    "Jag har då aldrig varit med om maken! \n" +

                    "Jag sittades och sova? Nej, konstapeln. Sådant må andra människor ägna sig åt. Jag vilade möjligen ögonen en stund.\n" +
                "Dessutom har jag mycket ont i min rygg och att sitta länge gör det mycket värre.",



         

                InInvestigatorsNotes =
                    "Lady Eleanor uppträder kyligt och tycks bli mycket arg över att bara tänka på offret."
            },

            new Suspect
            {
                Id = Guid.Parse("bbbbbbbb-2222-2222-2222-222222222222"),

                MurderCaseId = CaseId,

                Name = "Clara Bennett",

                Age = "21 år",

                Job = "Jungfru till lady Elenore",

                LifeSituation =
                    "Arbetar sedan ett år tillbaka åt Lady Eleanor Whitmore. Kommer ursprungligen från Brighton.",

                Role = "Passagerare i kupén",

                SuspectImg = "NightTrainMurder-SuspectTwoImg.png",

                Statement =
          

                    "Nej jag har aldrig sett mannen förut. Inte vad jag minst i alla fall. Han luktade väldigt starkt redan när vi klev in i kupen\n" +

                    "Jag talade aldrig med honom, jag hörd Lady Elenore säga något bryskt men hörde inte vad.\n" +

                    "Han var full men verkade mycket trött och stälde inte till bekymer.\n" +

                    "Lady Eleanor sade åt mig att försöka sova eftersom vi hade en lång resa framför oss. Men jag tror hon somnade förre mig.\n" +

                    "Jag gav henne en tablett emot ryggen, och det brukar få henne att dosa av. Vad? Morfin tror jag det heter.",

                InInvestigatorsNotes =
                    "Clara verkar nervös och aningen blyg, men svarar villigt på alla frågor."
            },

            new Suspect
            {
                Id = Guid.Parse("bbbbbbbb-3333-3333-3333-333333333333"),

                MurderCaseId = CaseId,

                Name = "Harold Finch",

                Age = "71 år",

                Job = "Pensionerad handelsman",

                LifeSituation =
                    "Änkeman och pensionerad köpman. Bor ensam i utkanten av Edinburgh.",

                Role = "Passagerare i kupén",

                SuspectImg = "NightTrainMurder-SuspectThreeImg.png",

                Statement =
             

                    "Va? Ni får tala högre, konstapeln. Hörseln är inte vad den en gång var.\n" +

                    "Jag sov större delen av resan, precis som jag alltid gör på tåg.\n" +

                    "Oberörd? Nej då, men när man nått min ålder är det inte mycket som längre förvånar en.\n" +

                    "Jag har överlevt två krig och fyrtio års äktenskap. Då lär man sig hålla huvudet kallt.\n" +

                    "I London besökte jag en gammal vän från ungdomens dagar. Vi gick i skolan tillsammans.\n" +

                    "Nej, jag kände inte den döde mannen och inte någon av de båda kvinnorna heller.\"",

                InInvestigatorsNotes =
                    "Harold Finch framstår som ovanligt lugn men hans berättelse innehåller inga tydliga motsägelser."
            },

       new Suspect
    {
        Id = Guid.Parse("bbbbbbbb-4444-4444-4444-444444444444"),

        MurderCaseId = CaseId,

        Name = "Dr. Charles Mortimer",

        Age = "34 år",

        Job = "Läkare",

        LifeSituation =
            "Gift och far till tre barn. Har praktiserat som läkare i sju år. Känd som ordningsam och har aldrig tidigare varit i kontakt med polisen.",

        Role = "Offrets läkare",

        SuspectImg = "NightTrainMurder-SuspectFourImg.png",

        Statement =
           

            "Ja, det stämmer, konstapeln. Jag var Arthur Millers läkare, även om jag inte behandlat honom särskilt länge.\n" +

            "Mr Miller sökte först vård för återkommande buksmärtor. Efter mina inledande undersökningar remitterade jag honom vidare till en specialistklinik i London.\n" +

            "Det visade sig dessvärre att han led av långt framskriden cancer.\n" +

            "Sjukdomen hade redan gått mycket långt och läkarna gav honom endast en kort tid kvar att leva.\n" +

            "Ja, jag skrev ut både smärtstillande tabletter och morfininjektioner för att hjälpa honom hantera smärtorna.\n" +

            "Men jag försäkrar er, konstapeln, att all medicinering skedde helt enligt medicinska rekommendationer för patienter i hans tillstånd.\n" +

            "Det är en fruktansvärd tragedi alltihop.\n",

        InInvestigatorsNotes =
            "Dr. Charles Mortimer framstår som uppriktigt förfärad över vad som inträffat. Under förhöret uppträder han nervöst men samarbetsvilligt och inga tydliga motsägelser framkommer."
    }

            };
    }
}
