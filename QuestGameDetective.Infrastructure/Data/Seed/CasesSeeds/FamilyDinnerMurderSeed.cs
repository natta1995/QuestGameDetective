using QuestGameDetective.Domain.Entities;
using QuestGameDetective.Domain.Enums;

namespace QuestGameDetective.Infrastructure.Data.Seed.CaseSeeds
{
    public static class FamilyDinnerMurderSeed
    {
        public static readonly Guid CaseId =
           
        Guid.Parse("33333333-3333-3333-3333-333333333333");

        public static readonly MurderCase Case = new()
        {
            Id = CaseId,

            Level = "Svår",

            Title = "Familjemiddagsmordet på Ravenshire Manor",

            ShortSummary =
                "Under en till synes stillsam familjemiddag faller den yngsta dottern plötsligt död ner efter att ha druckit ur sitt vinglas.",

            Victim = "Charlotte Ashbourne",

            VictimAge = "23 år",

            VictimJob = "Överklassdam",

            VictimLifeSituation =
                "Yngsta dottern i familjen Ashbourne. Levde ett skyddat liv på Ravenshire Manor",

            VictimImg = "FamilyDinnerMurder-VictimImg.png",

            Place =
                "Offrets familjebostad - Ravenshire Manor.",

            CauseOfDeath =
                "Akut arsenikförgiftning, stor dos som lätt till omedelbar död.",

            Weapon =
                "Arsenik, rester av giftet återfinns i vinglaset.",

            CrimeSceneImg = "FamilyDinnerMurder-CrimeScenImg.png",

            CrimeSceneImgText =
                "Brottsplatsfotografi – Middagsbordet efter dödsfallet",

            ClueImg = "FamilyDinnerMurder-FirstClueImg.png",

            ClueImgText =
                "Fotografi från Charlottes sovrum",

            SecondClueImg = "FamilyDinnerMurder-SecondClueImg.png",

            SecondClueImgText =
                "Kravbrev hittat i brodern Jonathan Ashbournes tillhörigheter ",

            CrimeSceneDescription =
                "Den traditionella söndagsmiddagen hölls i den stora matsalen på Ravenshire Manor.\n" +

                "När huvudrätten serverades tog Charlotte Ashbourne några klunkar ur sitt vinglas innan hon plötsligt började hosta våldsamt och föll ihop över bordet.\n" +

                "Familjens läkare anlände kort därefter och kunde endast konstatera att den unga kvinnan redan var avliden.\n" +

                "Vid senare undersökning återfanns tydliga spår av arsenik i offrets vinglas. Inga övriga glas eller maträtter visade däremot tecken på förgiftning.\n" +

                "Vid middagsbordet befann sig offrets föräldrar, hennes två systrar, brodern Jonathan Ashbourne, Charlottes fästman Thomas Fairford samt systern Helenas fästman Julian Pembroke, som anlände sent till middagen.\n" +

                "Trots familjens försök att beskriva relationerna som goda framkommer det snabbt under förhören att flera familjemedlemmar hyst stark bitterhet gentemot Charlotte under en längre tid.",

            SolutionText =
            "Charlotte Ashbourne mördades av sin syster Helena Ashbourne.\n" +

            "Under större delen av sitt liv hade Helena levt i skuggan av sin yngre syster, som ständigt behandlades som familjens favorit.\n" +

            "När Charlotte dessutom planerade att lämna Ravenshire Manor med Helenas fästman, stod hon inte ut längre.\n" +

            "Det visade sig att Helena tillförskaffat sig Arsenik nere i staden några veckor tidigare.\n" +

            "Pulvret gömdes i hennes ring och kunde enkelt släppas ner i systerns glas utan att någon märkte de när hon gick förbi.\n" +

            "Under det avslutande förhöret bröt Helena slutligen samman och erkände mordet.",

                    SolutionClues =
            "• Ett fotografi på Charlottes sovrum sängbord föreställer en mörkhårig man, men hennes fästman var tydligt rödhårig\n" +

            "• På samma bild framstår en resväska, offret hade tänkt rymma med sin systers fästman\n" +

            "• Den ända som gick upp under middagen var Helena.\n" +

            "• På Förhörsfotot syns Helena med en större berlockring, där giftet försvarats.\n" +

            "• Brodern hade mycket riktigt skulder, men inget som löstet av sin systers död.",

            KillerIndex = 1
        };

        public static readonly Suspect[] Suspects =
        {
            new Suspect
            {
                Id = Guid.Parse("dddddddd-1111-1111-1111-111111111111"),
                MurderCaseId = CaseId,
                Name = "Jonathan Ashbourne",
                Age = "31 år",
                Job = "Arvtagare",
                LifeSituation =
                    "Spelberoende och svårt skuldsatt efter flera misslyckade investeringar.",
                Role = "Offrets äldre broder",
                SuspectImg = "FamilyDinnerMurder-SuspectOneImg.png",

                Statement =
                

                    "Charlotte och jag stod aldrig varandra särskilt nära.\n" +

                    "Hon var yngst och kom undan med precis allting.\n" +

                    "Mor avgudade henne och far behandlade henne som om hon vore någon sorts prinsessa.\n" +

                    "Jag vill inte ens veta hur mycket pengar som lagts på hennes nöjen genom åren.\n" +

                    "Men tro inte att det betyder att jag önskade henne död.\n" +

                    "Mina föräldrar är gamla och redan svaga. Det här kommer ta livet av dem.\n" +

                    "Jag reste mig aldrig från bordet under middagen och jag rörde aldrig hennes glas.\n" +

                    "Och ja, jag spelar ibland. Men spelare och mördare är inte samma sak, konstapeln.",

                InInvestigatorsNotes =
                    "Jonathan uppträder arrogant men skakad."
            },

            new Suspect
            {
                Id = Guid.Parse("dddddddd-2222-2222-2222-222222222222"),
                MurderCaseId = CaseId,
                Name = "Helena Ashbourne",
                Age = "27 år",
                Job = "Överklassdam",
                LifeSituation =
                    "Bor fortfarande kvar på familjens herrgård och lever under sin fars strikta kontroll.",
                Role = "Offrets äldre syster",
                SuspectImg = "FamilyDinnerMurder-SuspectTwoImg.png",

                Statement =


                    "Charlotte hade ett märkligt sätt att få hela världen att kretsa kring henne.\n" +

                    "Vi hade våra meningsskiljaktigheter men det fanns ingen anledning för mig att önska henne död.\n" +

                    "Vi är båda trolovade och det var bara en tidsfråga innan vi båda gifte oss och flyttade ut.\n" +

                    "Ja, jag gick bort mot serveringsbordet under middagen men endast för att hämta mer vin.\n" +

                    "Jag gick förbi Charlotte men jag gick förbi halva bordet. Det är så fruktansvärt alltsammans.\n" +

                    "Allting gick så fort. Jag drog inte jämt med henne men hon var ändå min syster.",

                InInvestigatorsNotes =
                    "Helena framstår som nedstämd och ledsen. Hon torkar några tårar och snurrar nervöst på sina ringar."
            },

            new Suspect
            {
                Id = Guid.Parse("dddddddd-3333-3333-3333-333333333333"),
                MurderCaseId = CaseId,
                Name = "Thomas Fairford",
                Age = "29 år",
                Job = "Banktjänsteman",
                LifeSituation =
                    "Förlovad med Charlotte Ashbourne men relationen beskrivs som turbulent av flera familjemedlemmar.",
                Role = "Offrets Fästmannen",
                SuspectImg = "FamilyDinnerMurder-SuspectThreeImg.png",

                Statement =
                    

                    "Charlotte och jag planerade att gifta oss innan årets slut.\n" +

                    "Åtminstone var det planen.\n" +

                    "Vi har haft våra gräl den senaste tiden men jag älskade henne verkligen.\n" +

                    "Jag satt intill henne under hela middagen och jag såg ingen röra hennes glas.\n" +

                    "Men sådant är kanske heller inget man lägger märke till under en vanlig familjemiddag.\n" +

                    "Jag vet bara att hon plötsligt började hosta och sedan… sedan var hon borta.\n" +

                    "Jag skulle aldrig kunna skada Charlotte. Aldrig. Jag har älskat henne så länge jag kan minnas.",

                InInvestigatorsNotes =
                    "Thomas verkar uppriktigt förtvuivvlad, men förklarar hans relation med offret i mycket ljusare syn än alla andra förhörda."
            },

            new Suspect
            {
                Id = Guid.Parse("dddddddd-4444-4444-4444-444444444444"),
                MurderCaseId = CaseId,
                Name = "Margaret Ashbourne",
                Age = "35 år",
                Job = "Överklassdam",
                LifeSituation =
                    "Äldsta systern i familjen. Ogift och fungerar ofta som medlare mellan familjemedlemmarna.",
                Role = "Offrets äldsta syster",
                SuspectImg = "FamilyDinnerMurder-SuspectFourImg.png",

                Statement =
                    

                    "Jag vill bara att det här skall vara över.\n" +

                    "Charlotte kunde vara svår ibland men hon förtjänade inte detta.\n" +

                    "Bortskämd? Ja, kanske.\n" +

                    "Men det var mer mors och fars fel än hennes.\n" +

                    "Jag såg Helena lämna bordet under middagen. Hon sade att hon skulle hämta mer vin eller något av det slaget.\n" +

                    "Förstå mig rätt kommisarien, jag älskade min syster så som man skall älska en syster.\n" +

                    "Men hon älskade dramatik. Det vardagliga gav henne tristess och hon var mycket ... hennes känslor var på utsidan.\n" +

                    "Hon älskade Shakespeare... Det hade inte förvånat mig om hon iscensatt det hela själv.",

                InInvestigatorsNotes =
                    "Margaret verkar nervös men hennes berättelse förblir konsekvent genom hela utredningen."
            }
        };
    }
}