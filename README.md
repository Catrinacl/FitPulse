FitPulse – Fitness Booking & Management System

Eksamensprojekt i C# - System til håndtering af holdbooking (for medlemmer) og administration.

Valg af teknologi til medlemsapplikation:
Medlemsapplikationen MemberMAUI er udviklet i .NET MAUI til Windows Machine. 
Applikationen har ikke direkte adgang til databasen eller forretningslaget, men kommunikerer kun med FitPulseAPI med `HttpClient` og JSON.

-------------------------------------------------------------------------------------------------------------

Solution-strukturen:

Løsningen er opbygget som en lagdelt arkitektur fordelt på 7 projekter:

* DTO: Indeholder Data Transfer Objects (`InstructorDTO`, `ClassTypeDTO`, `FitnessClassDTO`, `MemberDTO`, `BookingDTO`, `CreateBookingDTO`), som bruges på tværs af alle lag og i API-kontrakterne.
* DataAccess: Indeholder databasemodeller, `FitPulseDbContext`, Mappers, Repositories og repository-interfaces mod SQL Server (`FitPulseDb`).
* BusinessLogic: Indeholder service-klasser og interfaces, der sikrer alle forretningsregler (fx kapacitetstjek, dobbeltbooking, aktivt medlemskab og instruktøroverlap).
* FitPulseAPI: Controller-baseret Web API, der eksponerer REST-endpoints til medlemsappen.
* AdminMVC: MVC-webapplikation til centerets personale (instruktørstyring, holdplan og check-in).
* MemberMAUI: MAUI-app til medlemmer (login, holdoversigt med filtrering, booking og afmelding).
* Tests: xUnit-testprojekt til verificering af forretningsreglerne i `BusinessLogic`.

Begrundelse for organisering af dataadgang:
Både AdminMVC og FitPulseAPI refererer til de samme klassebiblioteker (BusinessLogic, DataAccess og DTO) og arbejder op imod den samme SQL Server-database (`FitPulseDb`). Derfor vedligeholdes databasemodellen, EF Core-migrationer og forretningslogikken kun ét sted, så administrationsportalen og medlemsappen aldrig kan komme ud af sync med hinanden.

-------------------------------------------------------------------------------------------------------------

Sådan starter man løsningen:

1. Database: Åbn "Package Manager Console" i Visual Studio, vælg "DataAccess" som Default project, og kør `Update-Database` (hvis databasen ikke allerede er oprettet).
2. Startup-projekter: Højreklik på Solution "FitPulse" -> Configure Startup Projects...-> vælg "Multiple startup projects", og sæt "Action" til "Start" for:
   * `AdminMVC`
   * `FitPulseAPI` (kører på `https://localhost:7201`)
   * `MemberMAUI` (vælg "Windows Machine" som target i værktøjslinjen)
3. Tryk F5 for at starte alle tre applikationer samtidig eller tryk på den grønne start-knap.
4. Unit tests: Åbn "Test" -> "Test Explorer" og klik "Run All Tests" for at køre testene i `Tests`-projektet.

-------------------------------------------------------------------------------------------------------------

Oversigt over API Endpoints (`FitPulseAPI`)

| Metode   | Endpoint                                | Beskrivelse                                     |
| -------- | --------------------------------------- | ----------------------------------------------- |
| `GET`    | `/api/instructors`                      | Henter alle aktive instruktører                 |
| `GET`    | `/api/classtypes`                       | Henter alle holdtyper                           |
| `GET`    | `/api/fitnessclasses/upcoming`          | Henter kommende hold (valgfri filtrering)       |
| `GET`    | `/api/fitnessclasses/{id}`              | Henter detaljer om et bestemt hold              |
| `GET`    | `/api/members/by-number/{memberNumber}` | Slår et medlem op ud fra medlemsNr              |
| `GET`    | `/api/bookings/{id}`                    | Henter en bestemt booking                       |
| `GET`    | `/api/bookings/member/{memberId}`       | Henter alle bookinger for et bestemt medlem     |
| `POST`   | `/api/bookings`                         | Opretter en ny holdbooking (`CreateBookingDTO`) |
| `DELETE` | `/api/bookings/{id}`                    | Afmelder/sletter en booking                     |

-------------------------------------------------------------------------------------------------------------

Testbrugere og adgang

* Administrations siden (AdminMVC): Åbner direkte på forsiden uden login.
* Medlemsapp (MemberMAUI): Medlemmer skal logge ind med deres medlemsNr på forsiden:
	* Aktivt medlem (kan booke hold): `1001` 
	* Medlem på bero (afvises ved booking): `1003`