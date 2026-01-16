using NodaTime;

var dateTimeNow = DateTime.Now;      // Lokale Zeit – aber welche genau?
var utc = dateTimeNow.ToUniversalTime(); // Annahmen über die Zeitzone

Console.WriteLine(utc);

IClock clock = SystemClock.Instance;

// Absoluter Zeitpunkt (immer UTC, eindeutig)
Instant nodaTimeNow = clock.GetCurrentInstant();

// Explizite Umwandlung in Zeitzone
DateTimeZone berlin = DateTimeZoneProviders.Tzdb["Europe/Berlin"];
ZonedDateTime localTime = nodaTimeNow.InZone(berlin);

Console.WriteLine(localTime);
