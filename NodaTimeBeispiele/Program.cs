using NodaTime;

///einfaches beispiel wie NodaTime funktioniert
///
// Erstelle ein LocalDateTime-Objekt für den 1. Januar 2023 um 12:00 Uhr
LocalDateTime localDateTime = new LocalDateTime(2023, 1, 1, 12, 0);
// Alternativ: Erzeuge ein LocalDateTime aus der aktuellen Systemzeit
localDateTime = LocalDateTime.FromDateTime(DateTime.Now);

// Definiere eine Zeitzone: In diesem Fall 'Europe/Berlin'
DateTimeZone berlinZone = DateTimeZoneProviders.Tzdb["Europe/Berlin"];

// Wandle LocalDateTime in ein ZonedDateTime um
ZonedDateTime zonedDateTime = localDateTime.InZoneStrictly(berlinZone);

// Ausgabe des ZonedDateTime
Console.WriteLine($"ZonedDateTime in Berlin: {zonedDateTime}");

// Wandle in eine andere Zeitzone um, z.B. 'America/New_York'
DateTimeZone newYorkZone = DateTimeZoneProviders.Tzdb["America/New_York"];
ZonedDateTime newYorkZonedDateTime = zonedDateTime.WithZone(newYorkZone);

// Ausgabe des umgewandelten ZonedDateTime
Console.WriteLine($"ZonedDateTime in New York: {newYorkZonedDateTime}");

// Berechne die Differenz zwischen den beiden Zeiten
var offsetDiff = zonedDateTime.Offset - newYorkZonedDateTime.Offset;
Console.WriteLine($"Offset-Differenz: {offsetDiff}");
Console.WriteLine();


/// 3 Beispiel für die Verwendung von NodaTime
/// Zeitzonen
Console.WriteLine("Lokale Zeit – aber welche genau?");
var dateTimeNow = DateTime.Now;
Console.WriteLine("Annahmen über die Zeitzone");
Console.WriteLine(dateTimeNow);
Console.WriteLine();
IClock clock = SystemClock.Instance;
// Absoluter Zeitpunkt (immer UTC, eindeutig)
Instant nodaTimeNow = clock.GetCurrentInstant();
// Explizite Umwandlung in Zeitzone
DateTimeZone berlin = DateTimeZoneProviders.Tzdb["Europe/Berlin"];
ZonedDateTime localTime = nodaTimeNow.InZone(berlin);
Console.WriteLine("ZonedDateTime");
Console.WriteLine(localTime);
Console.WriteLine();

/// Problem mit Sommerzeit
Console.WriteLine("Sommerzeit");
DateTime dateTimeStart = new DateTime(2025, 3, 30, 1, 0, 0);
DateTime dateTimeEnd = new DateTime(2025, 3, 30, 3, 0, 0);
TimeSpan diff = dateTimeEnd - dateTimeStart; 

Console.WriteLine($"TimeSpan {diff.Hours}");

// Zeitzone bewusst festlegen
var nodaTimezone = DateTimeZoneProviders.Tzdb["Europe/Berlin"];
// AtStrictly wandelt LocalDateTime in ZonedDateTime um
ZonedDateTime start = nodaTimezone.AtStrictly(new LocalDateTime(2025, 3, 30, 1, 0));
ZonedDateTime end = nodaTimezone.AtStrictly(new LocalDateTime(2025, 3, 30, 3, 0));
Duration duration = end - start;

Console.WriteLine($"Duration {duration.TotalHours}");


// Datum und Uhrzeit ohne Zeitzone
DateOnly meetingDay = new DateOnly(2026, 1, 1);
TimeOnly meetingTime = new TimeOnly(12, 00);
// Implizite Annahme: lokale Zeit
// In welcher Zeitzone?
// Kind ist Unspecified
var meeting = meetingDay.ToDateTime(meetingTime);
Console.WriteLine(meeting);

// Besser: explizit mit Zeitzone
// Nur Tag
LocalDate localDate = new LocalDate(2026, 1, 1);
// Nur Zeit
LocalTime localTimeOnly = new LocalTime(12, 0);
localDateTime = localDate + localTimeOnly;
// Explizit in Zeitzone
zonedDateTime = nodaTimezone.AtStrictly(localDateTime);
Console.WriteLine(zonedDateTime);
Console.WriteLine(localDateTime);




