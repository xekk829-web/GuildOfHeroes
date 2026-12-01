// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");

guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);
List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
}
else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

Console.WriteLine();
Console.WriteLine("--------------------------------");
Console.WriteLine("ДОПОЛНИТЕЛЬНЫЕ ЗАДАНИЯ");
Console.WriteLine("--------------------------------");
Console.WriteLine();

List<Hero> healthy = guild.SelectHealthy(120);

Console.WriteLine("Здоровые герои:");
foreach (Hero hero in healthy) {
    Console.WriteLine($"{hero.Name} ({hero.Health})");
}
Console.WriteLine();

Console.WriteLine("До удаления героя из подборки здоровых");
Console.WriteLine($"В подборке: {healthy.Count} героев");
Console.WriteLine($"В гильдии: {guild.MemberCount} героев");

if (strongest != null) {
    healthy.Remove(strongest);
}

Console.WriteLine("После удаления героя из подборки здоровых");
Console.WriteLine($"В подборке: {healthy.Count} героев");
Console.WriteLine($"В гильдии: {guild.MemberCount} героев");

Console.WriteLine();
Console.WriteLine("--------------------------------");
Console.WriteLine("САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ");
Console.WriteLine("--------------------------------");
Console.WriteLine();

Music hm = new Music("Heavy Metal", "Kai Angel & 9mice", 2023);
Music shqcore = new Music("Shqcore", "Sqwore", 2025);
Music militantum = new Music("MILITANTUM", "тёмный принц", 2026);

MusicCollection musicCollection = new MusicCollection("Моя коллекция");
musicCollection.AddAlbum(hm);
musicCollection.AddAlbum(shqcore);
musicCollection.AddAlbum(militantum);

hm.Type = "EP";

Console.WriteLine($"Оценка альбома \"{shqcore.Name}\" до вызова: {shqcore.Rating} с {shqcore.NumberOfRatings} оценок пользователей");

shqcore.AddRating(5);
shqcore.AddRating(4);
shqcore.AddRating(5);

Console.WriteLine($"Оценка альбома \"{shqcore.Name}\" после трёх правильных вызовов: {shqcore.Rating} с {shqcore.NumberOfRatings} оценок пользователей");

shqcore.AddRating(6);
shqcore.AddRating(-2);

Console.WriteLine($"Оценка альбома \"{shqcore.Name}\" после двух неправильных вызовов (не изменился): {shqcore.Rating} с {shqcore.NumberOfRatings} оценок пользователей");

hm.AddRating(3);
hm.AddRating(4);
hm.AddRating(3);

militantum.AddRating(5);
militantum.AddRating(4);
militantum.AddRating(4);

foreach (Music album in musicCollection.GetAlbums()) {
    if (album.IsRecommended(4.0)) {
        Console.WriteLine($"Альбом \"{album.Name}\" от {album.Artist} можно слушать");
    }
    else {
        Console.WriteLine($"Альбом \"{album.Name}\" от {album.Artist} нельзя слушать");
    }
}

Console.WriteLine();
Console.WriteLine("Практическая №3");
Console.WriteLine();
Console.WriteLine("Создаём альбомы с годами 1500, 2027 и 2000, а также с пустыми названиями/артистами и названиями/артистами с пробелами:");

Music alb1 = new Music("    Test Album 1       ", "Und", 1500);
Music alb2 = new Music("    ", "    Und      ", 2027);
Music alb3 = new Music("     Test Album 3     ", "    ", 2000);

Console.WriteLine(alb1.GetInfo());
Console.WriteLine();
Console.WriteLine(alb2.GetInfo());
Console.WriteLine();
Console.WriteLine(alb3.GetInfo());
Console.WriteLine();

Console.WriteLine();
Console.WriteLine("Практическая №4 и №5");
Console.WriteLine("Список был создан заранее в первой практической (находится выше), но в шаге 13 Практической №4 был заменён на класс MusicCollection.");
Console.WriteLine();

Music sandman = new Music("Песочный человек", "17 SEVENTEEN", 2022);
musicCollection.AddAlbum(sandman);

Console.WriteLine($"Количество: {musicCollection.AlbumCount()}");

if (musicCollection.AlbumCount() > 0) {
    List<Music> albums = musicCollection.GetAlbums();
    Console.WriteLine($"Первый альбом: {albums[0]} | Последний: {albums[albums.Count - 1]}");
}

int counter = 1;
foreach (Music album in musicCollection.GetAlbums()) {
    Console.WriteLine($"=== АЛЬБОМ {counter} ===");
    Console.WriteLine(album.GetInfo());
    Console.WriteLine();
    counter++;
}

int musicAfter2024 = 0;
foreach (Music album in musicCollection.GetAlbums()) {
    if (album.Year > 2024) {
        musicAfter2024++;
    }
}
Console.WriteLine($"Альбомов, вышедших после 2024: {musicAfter2024}");

sandman.AddRating(5);
Console.WriteLine($"Количество оценок альбома {sandman.Name} после добавления");
Console.WriteLine($"У самого объекта: {sandman.NumberOfRatings}");

Music? findedAlbum = musicCollection.FindAlbum("Песочный человек", "17 SEVENTEEN");

if (findedAlbum != null) {
    Console.WriteLine($"В списке: {findedAlbum.NumberOfRatings}");
}