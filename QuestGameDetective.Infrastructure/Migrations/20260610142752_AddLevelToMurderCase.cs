using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuestGameDetective.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLevelToMurderCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Level",
                table: "MurderCases",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "ClueImg", "CrimeSceneDescription", "CrimeSceneImg", "Level", "SecondClueImg", "ShortSummary", "SolutionClues", "SolutionText", "VictimImg", "VictimJob", "VictimLifeSituation", "Weapon" },
                values: new object[] { "LibraryMurder-ClueOneImg.png", "Lord Cedric Blackwood påträffades död i sitt privata bibliotek av husets butler omkring halv nio på aftonen. Polisen anlände till herrgården kort därefter.\nDen avlidne låg livlös vid sitt skrivbord med en skottskada mot huvudet. Intill offrets högra hand återfanns en revolver, senare identifierad som tillhörande Sir Blackwood själv.\nVapnets hölster återfanns i den översta skrivbordslådan i biblioteket, vilket antyder att revolvern nyligen tagits fram.\nBiblioteket uppvisade inga tydliga tecken på strid, inbrott eller annan våldsam oordning. Detsamma gällde övriga delar av bostaden.\nPå golvet bakom skrivbordet återfanns dessutom ett handskrivet brev, vilket vid första anblick förefaller vara ett självmordsbrev. (Se fotografi — bevismaterial.)\nTrots detta framstår flera detaljer på brottsplatsen som märkligt arrangerade, vilket väcker misstanke om att dödsfallet inte är fullt så enkelt som det först verkar.", "LibraryMurder-CrimeSceneImg.png", "Medel", "LibraryMurder-ClueTwoImg.png", "Den förmögne affärsmannen Lord Cedric Blackwood hittas död på golvet i sitt privata bibliotek.", "• På flera fotografier syns att Sir Blackwood konsekvent använde vänster hand vid skrivande och tedrickande.\n• På brottsplatsfotografiet återfanns revolvern placerad nära offrets högra hand trots att offret var vänsterhänt.\n• Självmordsbrevet uppvisar tydliga drag av att ha skrivits av en högerhänt person.\n• De övriga misstänkta hade känt Sir Blackwood i många år och var väl medvetna om hans vänsterhänthet.\n• Edmund Blackwood hade endast vistats i huset under en kortare tid och saknade samma kännedom om offrets vanor. \n• Som ända levade släktning, ärvde Edmund Blackwood naturligt sin farbrors förmögenhet.", "Sir Cedric Blackwood mördades av sin brorson Edmund Blackwood, som under en längre tid dragit på sig betydande skulder och såg sin farbror som sin sista möjlighet till ekonomisk räddning.\nUtredningen tog en avgörande vändning när det framkom att Sir Blackwood var vänsterhänt. På både skrivbordet och i övriga delar av biblioteket återfanns personliga föremål konsekvent placerade till vänster om honom.\nTrots detta återfanns revolvern intill offrets högra hand, och skottskadan tydde på att vapnet avfyrats från höger sida.\nDet handskrivna självmordsbrevet visade dessutom tydliga tecken på att ha skrivits av någon som använt höger hand.\nDe övriga misstänkta hade alla arbetat eller levt nära Lord Blackwood under många års tid och kände väl till hans vänsterhänthet. Edmund däremot hade endast vistats i huset under en kortare period.\nSammantaget pekar bevisningen mot att brottsplatsen medvetet arrangerats för att efterlikna ett självmord.", "LibraryMurder-VictimImg.png", "Framgångsrik affärsman", "Levde i stor herrgård tillsammans med tjänstefolk och sin brorson. Mycket förmögen. Ogift och utan barn. Enda kvarvarande familj är hans brorson.", "Revolver som återfinns på brottsplatsen intill offret" });

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CauseOfDeath", "ClueImg", "CrimeSceneDescription", "CrimeSceneImg", "Level", "Place", "SecondClueImg", "ShortSummary", "VictimImg", "Weapon" },
                values: new object[] { "Andningsstillestånd orsakat av en kraftig överdos av morfinbaserat medel.", "NightTrainMurder-ClueOneImg.png", "Arthur Miller påträffades död strax före gryningen av konduktören under nattågets färd mot Edinburgh.\nKupédörren hade varit låst från insidan större delen av natten och inga vittnen hade sett någon lämna eller beträda kupén efter att tåget lämnat London.\nEndast tre andra personer befann sig i förstaklasskupén under resan.\nOffret satt tillbakalutad i sin sittplats och såg vid första anblick ut att ha somnat. Först när konduktören försökte väcka mannen upptäcktes att han var avliden.\nEn mindre injektionsspruta återfanns i samband med detta på golvet. På offrets högra arm kunde dessutom ett mindre stickmärke observeras.\nTrots den ovanliga situationen återfanns inga tydliga tecken på kamp eller våld inne i kupén.\nFlera passagerare uppgav däremot att offret under kvällen luktat kraftigt av alkohol och verkat ovanligt avslappnad trots sin enkla klädsel och det dyra resesällskapet.", "NightTrainMurder-CrimeScenImg.png", "Lätt", "Brottet ägde rum i förstaklasskupé på ett rörandes nattåg.", "NightTrainMurder-ClueTwoImg.png", "En man återfinns död i en tågkupé under nattresan mellan London och Edinburgh.", "NightTrainMurder-VictimImg.png", "Injektionsspruta återfunnen på golvet i kupen (se brottsplatsbild)." });

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CauseOfDeath", "ClueImg", "CrimeSceneImg", "Level", "Place", "Priority", "SecondClueImg", "SecondClueImgText", "SolutionClues", "SolutionText", "VictimImg", "VictimLifeSituation", "Weapon" },
                values: new object[] { "Akut arsenikförgiftning, stor dos som lätt till omedelbar död.", "FamilyDinnerMurder-FirstClueImg.png", "FamilyDinnerMurder-CrimeScenImg.png", "Svår", "Offrets familjebostad - Ravenshire Manor.", 1, "FamilyDinnerMurder-SecondClueImg.png", "Kravbrev hittat i brodern Jonathan Ashbournes tillhörigheter ", "• Ett fotografi på Charlottes sovrum sängbord föreställer en mörkhårig man, men hennes fästman var tydligt rödhårig\n• På samma bild framstår en resväska, offret hade tänkt rymma med sin systers fästman\n• Den ända som gick upp under middagen var Helena.\n• På Förhörsfotot syns Helena med en större berlockring, där giftet försvarats.\n• Brodern hade mycket riktigt skulder, men inget som löstet av sin systers död.", "Charlotte Ashbourne mördades av sin syster Helena Ashbourne.\nUnder större delen av sitt liv hade Helena levt i skuggan av sin yngre syster, som ständigt behandlades som familjens favorit.\nNär Charlotte dessutom planerade att lämna Ravenshire Manor med Helenas fästman, stod hon inte ut längre.\nDet visade sig att Helena tillförskaffat sig Arsenik nere i staden några veckor tidigare.\nPulvret gömdes i hennes ring och kunde enkelt släppas ner i systerns glas utan att någon märkte de när hon gick förbi.\nUnder det avslutande förhöret bröt Helena slutligen samman och erkände mordet.", "FamilyDinnerMurder-VictimImg.png", "Yngsta dottern i familjen Ashbourne. Levde ett skyddat liv på Ravenshire Manor", "Arsenik, rester av giftet återfinns i vinglaset." });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-1111-1111-1111-111111111111"),
                columns: new[] { "Job", "LifeSituation", "Name", "Statement", "SuspectImg" },
                values: new object[] { "Arbetat som butler för Cedric Blackwood i över tjugio år.", "Aldrig gift, inga barn och bor i ett litet rum på nedre botten. Enda familjen är en sjuk syster i Brighton.", "Mr. Harry Hargreaves", "Jag befann mig i mitt rum större delen av aftonen, sir. På fredagar brukar jag erhålla några timmars ledighet.\nI vanliga fall hade jag gått till den lokala puben, men sedan min syster insjuknade går större delen av min lön till hennes uppehälle.\nKriget har tagit både hennes son och make och nu är hon mycket sjuk.\nJag hade önskat flytta ned till Brighton för att finna arbete där och ta hand om henne, men sir Blackwood vägrar låta mig lämna min tjänst.\nUtan ett ordentligt rekommendationsbrev från min arbetsgivare lär ingen vilja anställa mig.\nJa, det var jag som fann honom. Eftersom jag stannade inne, gick jag upp till biblioteket med en kopp te vid halv åtta.\nOch där låg han redan död. Jag har inte hört något skott, men radion stod på större delen av eftermiddagen. \n", "LibraryMurder-SuspectOneImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "LifeSituation", "Statement", "SuspectImg" },
                values: new object[] { "Edmund framstå som lugn och hjälpsam men svarar undvikande på frågor om vad för affärsmöjligheter han ville undersöka.", "Rest och ägnat sig åt små försök till företag som inte lyckats. Bott hos sir Blackwood i tre veckor.", "Jag tillbringade större delen av aftonen ute i staden. Jag kom till London för att undersöka några affärsmöjligheter och träffade därför ett par bekanta.\nFarbror Cedric har varit vänlig nog att låta mig bo hos honom medan jag försöker etablera mig här.\nDet som hänt är så tragiskt. Vi stod kanske inte varandra särskilt nära, men jag hade hoppats få lära känna honom bättre.\nFarbror var trots allt en äldre man. Hans hälsa hade försämrats den senaste tiden och arbetet verkade vara det enda han levde för.\nSom jag förstått det hade han blivit alltmer tillbakadragen under de senaste månaderna.\nSom sagt var jag inte hemma när det hände. Jag befann mig på andra sidan London tillsammans med några vänner.\nPersonligen har jag svårt att tro att någon skulle vilja honom illa. Om ni frågar mig låter det hela mer som en tragisk olycka eller något han själv valt.", "LibraryMurder-SuspectTwoImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-3333-3333-3333-333333333333"),
                columns: new[] { "InInvestigatorsNotes", "Job", "LifeSituation", "Statement", "SuspectImg" },
                values: new object[] { "Mrs Bloom verkar mest irriterad och arg över att ha behövt komma ner till stationen.", "Arbetat som hushållerska hos sir Cedric Blackwood i över femtion år.", "Änka, en vuxen dotter. Bosatt i en liten etta ett stenkast från brottsplatsen.", "Jag förstår fortfarande inte varför jag behövde föras hit till polisstationen! Folk kommer börja tala, det är jag övertygad om.\nJa, Sir Cedric kunde stundtals vara en besvärlig herre att arbeta för, men det betyder inte att jag önskade livet ur honom.\nSjälvmord? hm... det vet jag inget om. Men det måste ha varit så. Ingen ville honom illa.\nNågot skott hörde jag inte, nej. Men jag får medge att jag inte befann mig i huset under hela aftonen.\nVid halv sju höll jag på att förbereda kvällsmaten när jag råkade välta en hel kanna lingondricka över mina kläder.\nSå mellan halv sju och åtta befann jag mig hemma för att byta om. Något jag skäms en aning över att behöva erkänna.\n", "LibraryMurder-SuspectThreeImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-4444-4444-4444-444444444444"),
                columns: new[] { "Age", "InInvestigatorsNotes", "Statement", "SuspectImg" },
                values: new object[] { "61 år", "Affärspartnern framstår som samlad men mycket upprörd över sin kambrats plötsliga död.", "Ja, det stämmer, konstapeln. Jag besökte Cedric tidigare under kvällen. Jag tittade förbi på väg hem från arbetet.\nJa, vi var i något av en konflikt. Cedric ville att vi skulle erbjuda arbete åt hans förbaskade brorson, och det hade jag inga som helst intentioner att gå med på.\nInte nog med att jag tvivlar starkt på att unge Edward någonsin utfört en ärlig dags arbete i hela sitt liv — det hade dessutom skapat problem inom firman.\nJag har nio barn, konstapeln. Tjugotvå barnbarn, varav åtminstone femton är i arbetsför ålder. Hur hade det sett ut om jag började dela ut tjänster enbart på grund av släktskap?\nFirman hade gått under innan året var slut, och det sade jag också till Cedric.\nDet var något som tyngde honom, men han insåg att jag hade rätt innan jag gick.", "LibraryMurder-Suspect-FourImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-1111-1111-1111-111111111111"),
                columns: new[] { "InInvestigatorsNotes", "Name", "Statement", "SuspectImg" },
                values: new object[] { "Lady Eleanor uppträder kyligt och tycks bli mycket arg över att bara tänka på offret.", "Lady Eleanor Winchester", "Jag reste till Edinburgh med min jungfru för att besöka min syster. En resa jag gör några gånger om året.\nDen döde mannen? Jag har aldrig sätt honom innan. Men det må jag säga, när man köper en förstaklasskupe och får sitta med en alkoliserad slusk! \nJag har då aldrig varit med om maken! \nJag sittades och sova? Nej, konstapeln. Sådant må andra människor ägna sig åt. Jag vilade möjligen ögonen en stund.\nDessutom har jag mycket ont i min rygg och att sitta länge gör det mycket värre.", "NightTrainMurder-SuspectOneImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "Job", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Clara verkar nervös och aningen blyg, men svarar villigt på alla frågor.", "Jungfru till lady Elenore", "Passagerare i kupén", "Nej jag har aldrig sett mannen förut. Inte vad jag minst i alla fall. Han luktade väldigt starkt redan när vi klev in i kupen\nJag talade aldrig med honom, jag hörd Lady Elenore säga något bryskt men hörde inte vad.\nHan var full men verkade mycket trött och stälde inte till bekymer.\nLady Eleanor sade åt mig att försöka sova eftersom vi hade en lång resa framför oss. Men jag tror hon somnade förre mig.\nJag gav henne en tablett emot ryggen, och det brukar få henne att dosa av. Vad? Morfin tror jag det heter.", "NightTrainMurder-SuspectTwoImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-3333-3333-3333-333333333333"),
                columns: new[] { "Statement", "SuspectImg" },
                values: new object[] { "Va? Ni får tala högre, konstapeln. Hörseln är inte vad den en gång var.\nJag sov större delen av resan, precis som jag alltid gör på tåg.\nOberörd? Nej då, men när man nått min ålder är det inte mycket som längre förvånar en.\nJag har överlevt två krig och fyrtio års äktenskap. Då lär man sig hålla huvudet kallt.\nI London besökte jag en gammal vän från ungdomens dagar. Vi gick i skolan tillsammans.\nNej, jag kände inte den döde mannen och inte någon av de båda kvinnorna heller.\"", "NightTrainMurder-SuspectThreeImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-4444-4444-4444-444444444444"),
                columns: new[] { "Age", "Statement", "SuspectImg" },
                values: new object[] { "34 år", "Ja, det stämmer, konstapeln. Jag var Arthur Millers läkare, även om jag inte behandlat honom särskilt länge.\nMr Miller sökte först vård för återkommande buksmärtor. Efter mina inledande undersökningar remitterade jag honom vidare till en specialistklinik i London.\nDet visade sig dessvärre att han led av långt framskriden cancer.\nSjukdomen hade redan gått mycket långt och läkarna gav honom endast en kort tid kvar att leva.\nJa, jag skrev ut både smärtstillande tabletter och morfininjektioner för att hjälpa honom hantera smärtorna.\nMen jag försäkrar er, konstapeln, att all medicinering skedde helt enligt medicinska rekommendationer för patienter i hans tillstånd.\nDet är en fruktansvärd tragedi alltihop.\n", "NightTrainMurder-SuspectFourImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-1111-1111-1111-111111111111"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Jonathan uppträder arrogant men skakad.", "Offrets äldre broder", "Charlotte och jag stod aldrig varandra särskilt nära.\nHon var yngst och kom undan med precis allting.\nMor avgudade henne och far behandlade henne som om hon vore någon sorts prinsessa.\nJag vill inte ens veta hur mycket pengar som lagts på hennes nöjen genom åren.\nMen tro inte att det betyder att jag önskade henne död.\nMina föräldrar är gamla och redan svaga. Det här kommer ta livet av dem.\nJag reste mig aldrig från bordet under middagen och jag rörde aldrig hennes glas.\nOch ja, jag spelar ibland. Men spelare och mördare är inte samma sak, konstapeln.", "FamilyDinnerMurder-SuspectOneImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Helena framstår som nedstämd och ledsen. Hon torkar några tårar och snurrar nervöst på sina ringar.", "Offrets äldre syster", "Charlotte hade ett märkligt sätt att få hela världen att kretsa kring henne.\nVi hade våra meningsskiljaktigheter men det fanns ingen anledning för mig att önska henne död.\nVi är båda trolovade och det var bara en tidsfråga innan vi båda gifte oss och flyttade ut.\nJa, jag gick bort mot serveringsbordet under middagen men endast för att hämta mer vin.\nJag gick förbi Charlotte men jag gick förbi halva bordet. Det är så fruktansvärt alltsammans.\nAllting gick så fort. Jag drog inte jämt med henne men hon var ändå min syster.", "FamilyDinnerMurder-SuspectTwoImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-3333-3333-3333-333333333333"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Thomas verkar uppriktigt förtvuivvlad, men förklarar hans relation med offret i mycket ljusare syn än alla andra förhörda.", "Offrets Fästmannen", "Charlotte och jag planerade att gifta oss innan årets slut.\nÅtminstone var det planen.\nVi har haft våra gräl den senaste tiden men jag älskade henne verkligen.\nJag satt intill henne under hela middagen och jag såg ingen röra hennes glas.\nMen sådant är kanske heller inget man lägger märke till under en vanlig familjemiddag.\nJag vet bara att hon plötsligt började hosta och sedan… sedan var hon borta.\nJag skulle aldrig kunna skada Charlotte. Aldrig. Jag har älskat henne så länge jag kan minnas.", "FamilyDinnerMurder-SuspectThreeImg.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-4444-4444-4444-444444444444"),
                columns: new[] { "LifeSituation", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Äldsta systern i familjen. Ogift och fungerar ofta som medlare mellan familjemedlemmarna.", "Offrets äldsta syster", "Jag vill bara att det här skall vara över.\nCharlotte kunde vara svår ibland men hon förtjänade inte detta.\nBortskämd? Ja, kanske.\nMen det var mer mors och fars fel än hennes.\nJag såg Helena lämna bordet under middagen. Hon sade att hon skulle hämta mer vin eller något av det slaget.\nFörstå mig rätt kommisarien, jag älskade min syster så som man skall älska en syster.\nMen hon älskade dramatik. Det vardagliga gav henne tristess och hon var mycket ... hennes känslor var på utsidan.\nHon älskade Shakespeare... Det hade inte förvånat mig om hon iscensatt det hela själv.", "FamilyDinnerMurder-SuspectFourImg.png" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Level",
                table: "MurderCases");

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "ClueImg", "CrimeSceneDescription", "CrimeSceneImg", "SecondClueImg", "ShortSummary", "SolutionClues", "SolutionText", "VictimImg", "VictimJob", "VictimLifeSituation", "Weapon" },
                values: new object[] { "housemap.png", "Lord Cedric Blackwood påträffades död i sitt privata bibliotek av husets butler omkring halv nio på aftonen. Polisen anlände till herrgården kort därefter.\nDen avlidne låg livlös vid sitt skrivbord med en skottskada mot huvudet. Intill offrets högra hand återfanns en revolver, senare identifierad som tillhörande Lord Blackwood själv. (Se brottsplatsfotografi.)\nVapnets hölster återfanns i den översta byrålådan i biblioteket, vilket antyder att revolvern nyligen tagits fram.\nBiblioteket uppvisade inga tydliga tecken på strid, inbrott eller annan våldsam oordning. Detsamma gällde övriga delar av bostaden.\nPå golvet bakom skrivbordet återfanns dessutom ett handskrivet brev, vilket vid första anblick förefaller vara ett självmordsbrev. (Se fotografi — bevismaterial.)\nTrots detta framstår flera detaljer på brottsplatsen som märkligt arrangerade, vilket väcker misstanke om att dödsfallet inte är fullt så enkelt som det först verkar.", "crimescene.png", "LibraryMurder-Letter.png", "Den förmögne affärsmannen Lord Cedric Blackwood hittas död på golvet i sitt privata bibliotek en fredagskväll.", "• På flera fotografier syns att Lord Blackwood konsekvent använde vänster hand vid skrivande och tedrickande.\n• På brottsplatsfotografiet återfanns revolvern placerad nära offrets högra hand trots att offret var vänsterhänt.\n• Självmordsbrevet uppvisar tydliga drag av att ha skrivits av en högerhänt person.\n• De övriga misstänkta hade känt Lord Blackwood i många år och var väl medvetna om hans vänsterhänthet.\n• Edmund Blackwood hade endast vistats i huset under en kortare tid och saknade samma kännedom om offrets vanor.", "Lord Cedric Blackwood mördades av sin brorson Edmund Blackwood, som under en längre tid dragit på sig betydande skulder och såg sin farbror som sin sista möjlighet till ekonomisk räddning.\nUtredningen tog en avgörande vändning när det framkom att Lord Blackwood var vänsterhänt. På både skrivbordet och i övriga delar av biblioteket återfanns personliga föremål konsekvent placerade till vänster om honom.\nTrots detta återfanns revolvern intill offrets högra hand, och skottskadan tydde på att vapnet avfyrats från höger sida.\nDet handskrivna självmordsbrevet visade dessutom tydliga tecken på att ha skrivits av någon som använt höger hand.\nDe övriga misstänkta hade alla arbetat eller levt nära Lord Blackwood under många års tid och kände väl till hans vänsterhänthet. Edmund däremot hade endast vistats i huset under en kortare period.\nSammantaget pekar bevisningen mot att brottsplatsen medvetet arrangerats för att efterlikna ett självmord.", "victim.png", "Affärsman - Delägare", "Levde i stor villa tillsammans med tjänstefolk och sin brorson. Mycket förmögen. Ogift och utan barn. Enda kvarvarande familj är hans bror och brorsbarn.", "Revolver som återfinns på brottsplatsen" });

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CauseOfDeath", "ClueImg", "CrimeSceneDescription", "CrimeSceneImg", "Place", "SecondClueImg", "ShortSummary", "VictimImg", "Weapon" },
                values: new object[] { "Andningsstillestånd orsakat av en kraftig överdos av morfinbaserat smärtstillande medel.", "trainbag.png", "Arthur Miller påträffades död strax före gryningen av konduktören under nattågets färd mot Edinburgh.\nKupédörren hade varit låst från insidan större delen av natten och inga vittnen hade sett någon lämna eller beträda kupén efter att tåget lämnat London.\nEndast tre andra personer befann sig i förstaklasskupén under resan: Lady Eleanor Whitmore, hennes tjänsteflicka Clara Bennett samt den pensionerade handelsmannen Harold Finch.\nOffret satt tillbakalutad i sin sittplats och såg vid första anblick ut att ha somnat. Först när konduktören försökte väcka mannen upptäcktes att han var avliden.\nEn mindre injektionsspruta återfanns senare under offrets säte. På offrets högra arm kunde dessutom ett mindre stickmärke observeras.\nTrots den ovanliga situationen återfanns inga tydliga tecken på kamp eller våld inne i kupén.\nFlera passagerare uppgav däremot att offret under kvällen luktat kraftigt av alkohol och verkat ovanligt avslappnad trots sin enkla klädsel och det dyra resesällskapet.", "traincrime.png", "Brottet ägde rum ombord på nattåget mellan London och Edinburgh, i en låst förstaklasskupé.", "doctorLetter.png", "En man återfinns död i en låst förstaklasskupé under nattresan mellan London och Edinburgh.", "victim_train.png", "Medicinsk injektionsspruta återfunnen under offrets säte." });

            migrationBuilder.UpdateData(
                table: "MurderCases",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CauseOfDeath", "ClueImg", "CrimeSceneImg", "Place", "Priority", "SecondClueImg", "SecondClueImgText", "SolutionClues", "SolutionText", "VictimImg", "VictimLifeSituation", "Weapon" },
                values: new object[] { "Akut arsenikförgiftning.", "tablebedroom.png", "familydinnercrime.png", "Ravenshire Manor, strax utanför London.", 2, "charlottediary.png", "Dagboks hittad under offrets säng", "• Endast Charlottes vinglas innehöll spår av arsenik.\n• Helena Ashbourne lämnade bordet ensam under middagen under förevändning att hämta mer vin.\n• På fotografiet från Charlottes sovrum syns en halvpackad resväska samt ett porträtt av Thomas Fairford.\n• Dagboksanteckningar återfunna i offrets rum visar att Charlotte planerade att bryta sin förlovning och rymma följande morgon.\n• På Helenas ring upptäcktes senare ett dolt fack innehållande rester av arsenik.", "Charlotte Ashbourne mördades av sin syster Helena Ashbourne.\nUnder större delen av sitt liv hade Helena levt i skuggan av sin yngre syster, som ständigt behandlades som familjens favorit.\nNär Charlotte dessutom planerade att lämna Ravenshire Manor tillsammans med Thomas Fairford växte Helenas bitterhet till hat.\nHelena hade sedan flera veckor tillbaka införskaffat arsenik som hon gömde i ett dolt fack i sin ring.\nUnder middagen lämnade hon bordet under förevändning att hämta mer vin och passade då på att hälla giftet i Charlottes glas.\nCharlotte drack först av vinet när huvudrätten serverades.\nI Charlottes sovrum återfanns en halvpackad resväska, privata brev samt dagboksanteckningar som tydligt visade att hon planerade att rymma följande morgon.\nUnder det avslutande förhöret bröt Helena slutligen samman och erkände mordet.", "youngsistervictim.png", "Yngsta dottern i familjen Ashbourne. Levde ett skyddat liv på Ravenshire Manor men planerade i hemlighet att lämna familjens herrgård.", "Arsenik blandat i offrets vinglas." });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-1111-1111-1111-111111111111"),
                columns: new[] { "Job", "LifeSituation", "Name", "Statement", "SuspectImg" },
                values: new object[] { "Arbetat som butler hela livet, de senaste 24 åren hos Lord Cedric Blackwood", "Aldrig gift, inga barn och bor i ett litet rum på nedervåningen. Enda familjen är en sjuk syster i Brighton.", "Mr. Hargreaves", "Förhörsrapport:\n\"Jag befann mig i mitt rum på nedre våningen större delen av aftonen, sir. På fredagar brukar jag erhålla några timmars ledighet.\nI vanliga fall hade jag tagit mig en promenad till den lokala puben, men sedan min syster insjuknade går större delen av min lön till hennes uppehälle.\nHon blev änka tidigare i år, och inte långt därefter stupade hennes ende son i kriget. Nu är hon så svag att hon knappt förmår lämna sin säng.\nJag hade önskat flytta ned till Brighton för att finna arbete där och ta hand om henne, men Lord Blackwood vägrar låta mig lämna min tjänst.\nUtan ett ordentligt rekommendationsbrev från min arbetsgivare lär ingen vilja anställa mig.\nMen kanske nu… efter alla dessa år i hans tjänst. Kanske kommer min lojalitet äntligen att betyda något.\nMörda honom? Nej, sir — absolut inte. Lord Blackwood må ha varit en egendomlig herre, men någon ond man var han inte.\nJa, det var jag som fann honom. Eftersom jag ändå stannade inne den kvällen gick jag upp till biblioteket med en kopp te vid halv åtta.\nOch där låg han redan död.\nJag hörde inget skott under aftonen, men radion stod på större delen av eftermiddagen. Dessutom är huset mycket väl ljudisolerat.\"", "butler.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "LifeSituation", "Statement", "SuspectImg" },
                values: new object[] { "Edmund försöker framstå som lugn och hjälpsam men svarar undvikande på frågor om sin ekonomi och de brev han påstår sig ha skrivit.", "Blev utslängd av sin far för tre veckor sedan. Hans farbror Lord Cedric Blackwood tog in honom i sitt hem och lät honom bo i gästrummet.", "Förhörsrapport:\n\"Jag tillbringade större delen av aftonen i mitt rum, där jag skrev brev och ordnade vissa personliga angelägenheter.\nInte för att det egentligen angår er, sir, men jag har flera betydande affärer under uppsegling. Min far, liksom min farfar före honom, var båda framstående män inom affärsvärlden.\nVem jag skrev till är av privat natur och har inget med denna utredning att göra.\nAtt jag skulle ha mördat min farbror är fullständigt befängt. Lord Cedric tog emot mig i sitt hem efter att relationen mellan min far och mig blivit... ansträngd.\nDäremot kan jag inte förneka att både butlern och hushållerskan vid flera tillfällen låtit sin bitterhet över honom komma till uttryck när de trott sig vara ensamma.\nVad jag själv tror? Självmord.\nJag råkade överhöra några av polismännen tala om ett brev som påträffats i biblioteket. Ett självmordsbrev, om jag förstod saken rätt.\nMin farbror började bli en gammal man. Hälsan svek honom allt mer för varje månad som gick, och relationerna inom hushållet hade länge varit ansträngda.\nDet är en tragisk historia, sir. Men jag fruktar att hans dalande liv till sist blev för mycket för farbror.\"", "nephew.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-3333-3333-3333-333333333333"),
                columns: new[] { "InInvestigatorsNotes", "Job", "LifeSituation", "Statement", "SuspectImg" },
                values: new object[] { "Hushållerskan verkar mest irriterad och arg, men samtidigt uppriktig.", "Hushållerska, arbetat hela livet inom hushållstjänst och de senaste 15 åren hos Lord Cedric Blackwood", "Änka, en vuxen dotter. Bosatt i en liten etta ett stenkast från huset.", "Förhörsrapport:\n\"Jag förstår fortfarande inte varför jag behövde föras hit till polisstationen. Folk kommer börja tala, det är jag övertygad om.\nJa, Sir Cedric kunde stundtals vara en besvärlig herre att arbeta för, men det betyder inte att jag önskade livet ur honom.\nJag var förargad över honom de senaste veckorna. Han klagade ständigt på min mat och påstod att den gjorde honom sjuk. Fullständigt trams, om ni frågar mig.\nNågot skott hörde jag inte, nej. Men jag får medge att jag inte befann mig i huset under hela aftonen.\nVid halv sju höll jag på att förbereda kvällsmaten när jag råkade välta en hel kanna lingondricka över mina kläder.\nSå mellan halv sju och åtta befann jag mig hemma för att byta om. Något jag skäms en aning över att behöva erkänna.\nOch om ni frågar mig har det inte varit annat än bekymmer sedan den där slyngeln Edward flyttade in.\nTidigare under dagen var även Sir Victor Hawthorne där, Lord Blackwoods affärspartner. När jag stod i trappan kunde jag inte undgå att höra hur de grälade i biblioteket.\nHade jag varit i er sits, sir, hade jag tagit mig ett ordentligt samtal med honom också.\"", "housekeeper.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-4444-4444-4444-444444444444"),
                columns: new[] { "Age", "InInvestigatorsNotes", "Statement", "SuspectImg" },
                values: new object[] { "66 år", "Affärspartnern framstår som samlad och vältalig, men samtidigt märkbart skakad över sin gamle väns bortgång.", "Polisens anteckningar:\n\"Ja, det stämmer, konstapeln. Jag besökte Cedric tidigare under dagen. Jag tittade förbi på väg hem från arbetet.\nCedric brukade emellanåt arbeta hemifrån efter lunchtid, och först tänkte jag att den diskussion vi haft tidigare under dagen kunde vänta till efter helgen.\nMen jag ändrade mig under hemvägen. Cedric ville att vi skulle erbjuda arbete åt hans förbaskade brorson, och det hade jag inga som helst intentioner att gå med på.\nInte nog med att jag tvivlar starkt på att unge Edward någonsin utfört en ärlig dags arbete i hela sitt liv — det hade dessutom skapat problem inom firman.\nJag har nio barn, konstapeln. Tjugotvå barnbarn, varav åtminstone femton är i arbetsför ålder. Hur hade det sett ut om jag började dela ut tjänster enbart på grund av släktskap?\nFirman hade gått under innan året var slut, och det sade jag också till Cedric.\nNär allt väl lagts fram medgav han faktiskt att jag hade en poäng.\nSjälvmord, säger ni? Nej... det har jag svårt att tro.\nCedric var sitt vanliga reserverade jag. Något trött kanske, men fullt samlad. Vi skakade hand, sade att vi skulle ses igen på måndag, och därefter gick jag hem.\nRedan före klockan sex var jag tillbaka i mitt eget hus.\"", "workPartner.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-1111-1111-1111-111111111111"),
                columns: new[] { "InInvestigatorsNotes", "Name", "Statement", "SuspectImg" },
                values: new object[] { "Lady Eleanor uppträder kyligt och kontrollerat men verkar genuint obekväm av hela situationen.", "Lady Eleanor Whitmore", "Förhörsrapport:\n\"Jag reste till Edinburgh för att besöka min syster. Hennes makes bortgång tidigare under året har tagit mycket hårt på henne.\nSova sittandes på ett tåg? Nej, konstapeln. Sådant må andra människor ägna sig åt. Jag vilade möjligen ögonen en stund.\nDen döde mannen hade jag aldrig tidigare sett.\nJag måste dock medge att jag fann det märkligt att en så enkelt klädd person reste i förstaklass.\nNär jag var ung hade människor en betydligt bättre förståelse för sin plats i samhället.\"", "trainlady.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "Job", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Clara verkar nervös men hennes berättelse förblir konsekvent under förhöret.", "Tjänsteflicka", "Lady Eleanors tjänsteflicka", "Förhörsrapport:\n\"Jag har arbetat hos Lady Eleanor i ungefär ett år nu.\nInnan dess tjänade jag hos en familj i Brighton.\nJag talade aldrig med den döde mannen. Han läste mest under resan och verkade hålla sig för sig själv.\nLady Eleanor sade åt mig att försöka sova eftersom vi hade en lång resa framför oss.\nJag tror faktiskt att hennes nåd somnade före mig. Hon snarkar lite ibland, förstår ni.\"", "trainmaid.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-3333-3333-3333-333333333333"),
                columns: new[] { "Statement", "SuspectImg" },
                values: new object[] { "Förhörsrapport:\n\"Va? Ni får tala högre, konstapeln. Hörseln är inte vad den en gång var.\nJag sov större delen av resan, precis som jag alltid gör på tåg.\nOberörd? Nej då, men när man nått min ålder är det inte mycket som längre förvånar en.\nJag har överlevt två krig och fyrtio års äktenskap. Då lär man sig hålla huvudet kallt.\nI London besökte jag en gammal vän från ungdomens dagar. Vi gick i skolan tillsammans.\nNej, jag kände inte den döde mannen och knappt någon av de andra passagerarna heller.\"", "oldman.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-4444-4444-4444-444444444444"),
                columns: new[] { "Age", "Statement", "SuspectImg" },
                values: new object[] { "31 år", "Förhörsrapport:\n\"Ja, det stämmer, konstapeln. Jag var Arthur Millers läkare, även om jag inte behandlat honom särskilt länge.\nMr Miller sökte först vård för återkommande buksmärtor. Efter mina inledande undersökningar remitterade jag honom vidare till en specialistklinik i London.\nDet visade sig dessvärre att han led av långt framskriden cancer.\nSjukdomen hade redan gått mycket långt och läkarna gav honom endast en kort tid kvar att leva.\nJa, jag skrev ut både smärtstillande tabletter och morfininjektioner för att hjälpa honom hantera smärtorna.\nMen jag försäkrar er, konstapeln, att all medicinering skedde helt enligt medicinska rekommendationer för patienter i hans tillstånd.\nDet är en fruktansvärd tragedi alltihop.\nMr Miller verkade visserligen nedstämd vid vårt senaste möte, men jag hade aldrig kunnat föreställa mig något sådant här.\"", "doctor.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-1111-1111-1111-111111111111"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Jonathan uppträder arrogant men verkar samtidigt genuint skakad över systerns död.", "Brodern", "Förhörsrapport:\n\"Charlotte och jag stod aldrig varandra särskilt nära.\nHon var yngst och kom undan med precis allting.\nMor avgudade henne och far behandlade henne som om hon vore någon sorts prinsessa.\nJag vill inte ens veta hur mycket pengar som lagts på hennes nöjen genom åren.\nMen tro inte att det betyder att jag önskade henne död.\nMina föräldrar är gamla och redan svaga. Det här kommer ta livet av dem.\nJag reste mig aldrig från bordet under middagen och jag rörde aldrig hennes glas.\nOch ja, jag spelar ibland. Men spelare och mördare är inte samma sak, konstapeln.\"", "dinnerbrother.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-2222-2222-2222-222222222222"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Helena framstår som känslomässigt instabil men försöker hela tiden behålla kontrollen över sig själv.", "Mellersta systern", "Förhörsrapport:\n\"Charlotte hade ett märkligt sätt att få hela världen att kretsa kring henne.\nMor och far såg henne nästan som någon sorts liten ängel.\nDet är nästan skrattretande när man tänker på det.\nMen trots våra meningsskiljaktigheter var hon fortfarande min syster.\nJa, jag gick bort mot serveringsbordet under middagen men endast för att hämta mer vin.\nNär jag kom tillbaka började far hosta igen och sedan… sedan föll Charlotte ihop.\nAllting gick så fruktansvärt fort.\"", "sister1.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-3333-3333-3333-333333333333"),
                columns: new[] { "InInvestigatorsNotes", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Thomas verkar uppriktigt förtvivlad men flera familjemedlemmar beskriver relationen som betydligt mindre lycklig än han själv påstår.", "Fästmannen", "Förhörsrapport:\n\"Charlotte och jag planerade att gifta oss innan årets slut.\nÅtminstone var det planen.\nVi har haft våra gräl den senaste tiden men jag älskade henne verkligen.\nJag satt intill henne under hela middagen och jag såg ingen röra hennes glas.\nMen sådant är kanske heller inget man lägger märke till under en vanlig familjemiddag.\nJag vet bara att hon plötsligt började hosta och sedan… sedan var hon borta.\nJag skulle aldrig kunna skada Charlotte. Aldrig.\"", "tablefiance.png" });

            migrationBuilder.UpdateData(
                table: "Suspects",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-4444-4444-4444-444444444444"),
                columns: new[] { "LifeSituation", "Role", "Statement", "SuspectImg" },
                values: new object[] { "Äldsta systern i familjen. Har aldrig gift sig och fungerar ofta som medlare mellan familjemedlemmarna.", "Äldre systern", "Förhörsrapport:\n\"Jag vill bara att det här skall vara över.\nCharlotte kunde vara svår ibland men hon förtjänade inte detta.\nBortskämd? Ja, kanske.\nMen det var mer mors och fars fel än hennes.\nJag såg Helena lämna bordet under middagen. Hon sade att hon skulle hämta mer vin men hon verkade snarare upprörd.\nHelenas fästman Julian anlände dessutom sent till middagen.\nIngen av mina systrar tycks ha varit särskilt lyckliga.\nOch folk frågar fortfarande varför jag valt att förbli ogift.\"", "bigsister2.png" });
        }
    }
}
