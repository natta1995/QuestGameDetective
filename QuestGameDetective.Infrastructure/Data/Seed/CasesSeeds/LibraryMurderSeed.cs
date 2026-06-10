using QuestGameDetective.Domain.Entities;
using QuestGameDetective.Domain.Enums;

namespace QuestGameDetective.Infrastructure.Data.Seed.CaseSeeds
{
    public static class LibraryMurderSeed
    {
        public static readonly Guid CaseId =
            Guid.Parse("11111111-1111-1111-1111-111111111111");

        public static readonly MurderCase Case = new()
        {
            Id = CaseId,

            Level = "Medel",

            Title = "Mordet i biblioteket på Kensington Row",


            ShortSummary =
                "Den förmögne affärsmannen Lord Cedric Blackwood hittas död på golvet i sitt privata bibliotek.",

            Victim = "Sir Cedric Blackwood",

            VictimAge = "69 år",

            VictimJob = "Framgångsrik affärsman",

            VictimLifeSituation =
                "Levde i stor herrgård tillsammans med tjänstefolk och sin brorson. Mycket förmögen. Ogift och utan barn. Enda kvarvarande familj är hans brorson.",

            VictimImg = "LibraryMurder-VictimImg.png",

            CrimeSceneImg = "LibraryMurder-CrimeSceneImg.png",

            CrimeSceneImgText =
                "Brottsplatsfotografi – Biblioteket",

            ClueImg = "LibraryMurder-ClueOneImg.png",

            ClueImgText =
                "Planlösning över fastigheten",

            SecondClueImg = "LibraryMurder-ClueTwoImg.png",

            SecondClueImgText =
                "Självmordsbrevet som hittades på brottsplatsen",

            CauseOfDeath =
                "En skottskada mot sidan av huvudet. Offret avled omedelbart.",

            Weapon = "Revolver som återfinns på brottsplatsen intill offret",

            Place = "Brottet begicks i offrets egen bostad, närmare bestämt i biblioteket.",

            CrimeSceneDescription =
                "Lord Cedric Blackwood påträffades död i sitt privata bibliotek av husets butler omkring halv nio på aftonen. Polisen anlände till herrgården kort därefter.\n" +

                "Den avlidne låg livlös vid sitt skrivbord med en skottskada mot huvudet. Intill offrets högra hand återfanns en revolver, senare identifierad som tillhörande Sir Blackwood själv.\n" +

                "Vapnets hölster återfanns i den översta skrivbordslådan i biblioteket, vilket antyder att revolvern nyligen tagits fram.\n" +

                "Biblioteket uppvisade inga tydliga tecken på strid, inbrott eller annan våldsam oordning. Detsamma gällde övriga delar av bostaden.\n" +

                "På golvet bakom skrivbordet återfanns dessutom ett handskrivet brev, vilket vid första anblick förefaller vara ett självmordsbrev. (Se fotografi — bevismaterial.)\n" +

                "Trots detta framstår flera detaljer på brottsplatsen som märkligt arrangerade, vilket väcker misstanke om att dödsfallet inte är fullt så enkelt som det först verkar.",

            SolutionText =
                "Sir Cedric Blackwood mördades av sin brorson Edmund Blackwood, som under en längre tid dragit på sig betydande skulder och såg sin farbror som sin sista möjlighet till ekonomisk räddning.\n" +

                "Utredningen tog en avgörande vändning när det framkom att Sir Blackwood var vänsterhänt. På både skrivbordet och i övriga delar av biblioteket återfanns personliga föremål konsekvent placerade till vänster om honom.\n" +

                "Trots detta återfanns revolvern intill offrets högra hand, och skottskadan tydde på att vapnet avfyrats från höger sida.\n" +

                "Det handskrivna självmordsbrevet visade dessutom tydliga tecken på att ha skrivits av någon som använt höger hand.\n" +

                "De övriga misstänkta hade alla arbetat eller levt nära Lord Blackwood under många års tid och kände väl till hans vänsterhänthet. Edmund däremot hade endast vistats i huset under en kortare period.\n" +

                "Sammantaget pekar bevisningen mot att brottsplatsen medvetet arrangerats för att efterlikna ett självmord.",

            SolutionClues =

                "• På flera fotografier syns att Sir Blackwood konsekvent använde vänster hand vid skrivande och tedrickande.\n" +

                "• På brottsplatsfotografiet återfanns revolvern placerad nära offrets högra hand trots att offret var vänsterhänt.\n" +

                "• Självmordsbrevet uppvisar tydliga drag av att ha skrivits av en högerhänt person.\n" +

                "• De övriga misstänkta hade känt Sir Blackwood i många år och var väl medvetna om hans vänsterhänthet.\n" +

                "• Edmund Blackwood hade endast vistats i huset under en kortare tid och saknade samma kännedom om offrets vanor. \n" +

                "• Som ända levade släktning, ärvde Edmund Blackwood naturligt sin farbrors förmögenhet.", 

            KillerIndex = 1
        };

        public static readonly Suspect[] Suspects =
        {
            new Suspect
            {
                Id = Guid.Parse("aaaaaaaa-1111-1111-1111-111111111111"),

                MurderCaseId = CaseId,

                Name = "Mr. Harry Hargreaves",

                Age = "52 år",

                Job =
                    "Arbetat som butler för Cedric Blackwood i över tjugio år.",

                LifeSituation =
                    "Aldrig gift, inga barn och bor i ett litet rum på nedre botten. Enda familjen är en sjuk syster i Brighton.",

                Role = "Offrets butler",

                SuspectImg = "LibraryMurder-SuspectOneImg.png",

                Statement =
     

                    "Jag befann mig i mitt rum större delen av aftonen, sir. På fredagar brukar jag erhålla några timmars ledighet.\n" +

                    "I vanliga fall hade jag gått till den lokala puben, men sedan min syster insjuknade går större delen av min lön till hennes uppehälle.\n" +

                    "Kriget har tagit både hennes son och make och nu är hon mycket sjuk.\n" +

                    "Jag hade önskat flytta ned till Brighton för att finna arbete där och ta hand om henne, men sir Blackwood vägrar låta mig lämna min tjänst.\n" +

                    "Utan ett ordentligt rekommendationsbrev från min arbetsgivare lär ingen vilja anställa mig.\n" +

                    "Ja, det var jag som fann honom. Eftersom jag stannade inne, gick jag upp till biblioteket med en kopp te vid halv åtta.\n" +

                    "Och där låg han redan död. Jag har inte hört något skott, men radion stod på större delen av eftermiddagen. \n" ,

                InInvestigatorsNotes =
                    "Mr. Hargreaves verkar skakad, men blir märkbart upprörd när samtalet kommer in på hans syster."
            },

            new Suspect
            {
                Id = Guid.Parse("aaaaaaaa-2222-2222-2222-222222222222"),

                MurderCaseId = CaseId,

                Name = "Edmund Blackwood",

                Age = "26 år",

                Job = "Arbetslös",

                LifeSituation =
                    "Rest och ägnat sig åt små försök till företag som inte lyckats. Bott hos sir Blackwood i tre veckor.",

                Role = "Offrets brorson",

                SuspectImg = "LibraryMurder-SuspectTwoImg.png", 

               

               Statement =

                "Jag tillbringade större delen av aftonen ute i staden. Jag kom till London för att undersöka några affärsmöjligheter och träffade därför ett par bekanta.\n" +

                "Farbror Cedric har varit vänlig nog att låta mig bo hos honom medan jag försöker etablera mig här.\n" +

                "Det som hänt är så tragiskt. Vi stod kanske inte varandra särskilt nära, men jag hade hoppats få lära känna honom bättre.\n" +

                "Farbror var trots allt en äldre man. Hans hälsa hade försämrats den senaste tiden och arbetet verkade vara det enda han levde för.\n" +

                "Som jag förstått det hade han blivit alltmer tillbakadragen under de senaste månaderna.\n" +

                "Som sagt var jag inte hemma när det hände. Jag befann mig på andra sidan London tillsammans med några vänner.\n" +

                "Personligen har jag svårt att tro att någon skulle vilja honom illa. Om ni frågar mig låter det hela mer som en tragisk olycka eller något han själv valt.",


                InInvestigatorsNotes =
                    "Edmund framstå som lugn och hjälpsam men svarar undvikande på frågor om vad för affärsmöjligheter han ville undersöka."
            },

            new Suspect
            {
                Id = Guid.Parse("aaaaaaaa-3333-3333-3333-333333333333"),

                MurderCaseId = CaseId,

                Name = "Mrs. Beatrice Bloom",

                Age = "61 år",

                Job =
                    "Arbetat som hushållerska hos sir Cedric Blackwood i över femtion år.",

                LifeSituation =
                    "Änka, en vuxen dotter. Bosatt i en liten etta ett stenkast från brottsplatsen.",

                Role = "Offrets hushållerska",

                SuspectImg = "LibraryMurder-SuspectThreeImg.png",

                Statement =

                    "Jag förstår fortfarande inte varför jag behövde föras hit till polisstationen! Folk kommer börja tala, det är jag övertygad om.\n" +

                    "Ja, Sir Cedric kunde stundtals vara en besvärlig herre att arbeta för, men det betyder inte att jag önskade livet ur honom.\n" +

                    "Självmord? hm... det vet jag inget om. Men det måste ha varit så. Ingen ville honom illa.\n" +

                    "Något skott hörde jag inte, nej. Men jag får medge att jag inte befann mig i huset under hela aftonen.\n" +

                    "Vid halv sju höll jag på att förbereda kvällsmaten när jag råkade välta en hel kanna lingondricka över mina kläder.\n" +

                    "Så mellan halv sju och åtta befann jag mig hemma för att byta om. Något jag skäms en aning över att behöva erkänna.\n" ,

               

                InInvestigatorsNotes =
                    "Mrs Bloom verkar mest irriterad och arg över att ha behövt komma ner till stationen."
            },

            new Suspect
            {
                Id = Guid.Parse("aaaaaaaa-4444-4444-4444-444444444444"),

                MurderCaseId = CaseId,

                Name = "Sir Victor Hawthorne",

                Age = "61 år",

                Job = "Framstående affärsman",

                LifeSituation =
                    "Boende i stor herrgård tillsammans med sin hustru och tjänstefolk. Flera vuxna barn och en handfull barnbarn.",

                Role = "Offrets affärspartner",

                SuspectImg = "LibraryMurder-Suspect-FourImg.png",

                Statement =

                    "Ja, det stämmer, konstapeln. Jag besökte Cedric tidigare under kvällen. Jag tittade förbi på väg hem från arbetet.\n" +

                    "Ja, vi var i något av en konflikt. Cedric ville att vi skulle erbjuda arbete åt hans förbaskade brorson, och det hade jag inga som helst intentioner att gå med på.\n" +

                    "Inte nog med att jag tvivlar starkt på att unge Edward någonsin utfört en ärlig dags arbete i hela sitt liv — det hade dessutom skapat problem inom firman.\n" +

                    "Jag har nio barn, konstapeln. Tjugotvå barnbarn, varav åtminstone femton är i arbetsför ålder. Hur hade det sett ut om jag började dela ut tjänster enbart på grund av släktskap?\n" +

                    "Firman hade gått under innan året var slut, och det sade jag också till Cedric.\n" +

                    "Det var något som tyngde honom, men han insåg att jag hade rätt innan jag gick.",

                InInvestigatorsNotes =
                    "Affärspartnern framstår som samlad men mycket upprörd över sin kambrats plötsliga död."
            }
        };
    }
}