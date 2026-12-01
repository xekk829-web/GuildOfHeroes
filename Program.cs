// Probe.Run();

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");

guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount++;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    for (int i = 1; i < guild.Heroes.Count; i++) {
        if (guild.Heroes[i].Health > strongest.Health) {
            strongest = guild.Heroes[i];
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

Console.WriteLine();
Console.WriteLine("--------------------------------");
Console.WriteLine("САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ");
Console.WriteLine("--------------------------------");
Console.WriteLine();

Music hm = new Music("Heavy Metal", "Kai Angel & 9mice", 2023);
Music shqcore = new Music("Shqcore", "Sqwore", 2025);
Music militantum = new Music("MILITANTUM", "тёмный принц", 2026);

MusicCollection musicCollection = new MusicCollection("Моя коллекция");
musicCollection.Albums.Add(hm);
musicCollection.Albums.Add(shqcore);
musicCollection.Albums.Add(militantum);
int counter = 1;

foreach (Music album in musicCollection.Albums) {
    Console.WriteLine($"=== АЛЬБОМ {counter} ===");
    Console.WriteLine(album.GetInfo());
    Console.WriteLine();
    counter++;
}

musicCollection.Albums[0].Type = "EP";

Console.WriteLine($"Оценка альбома \"{musicCollection.Albums[1].Name}\" до вызова: {musicCollection.Albums[1].Rating} с {musicCollection.Albums[1].NumberOfRatings} оценок пользователей");

musicCollection.Albums[1].AddRating(5);
musicCollection.Albums[1].AddRating(4);
musicCollection.Albums[1].AddRating(5);

Console.WriteLine($"Оценка альбома \"{musicCollection.Albums[1].Name}\" после трёх правильных вызовов: {musicCollection.Albums[1].Rating} с {musicCollection.Albums[1].NumberOfRatings} оценок пользователей");

musicCollection.Albums[1].AddRating(6);
musicCollection.Albums[1].AddRating(-2);

Console.WriteLine($"Оценка альбома \"{musicCollection.Albums[1].Name}\" после двух неправильных вызовов (не изменился): {musicCollection.Albums[1].Rating} с {musicCollection.Albums[1].NumberOfRatings} оценок пользователей");

musicCollection.Albums[0].AddRating(3);
musicCollection.Albums[0].AddRating(4);
musicCollection.Albums[0].AddRating(3);

musicCollection.Albums[2].AddRating(5);
musicCollection.Albums[2].AddRating(4);
musicCollection.Albums[2].AddRating(4);

foreach (Music album in musicCollection.Albums) {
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
Console.WriteLine("Практическая №4");
Console.WriteLine("Список был создан заранее в первой практической (находится выше), но в шаге 13 был заменён на класс MusicCollection.");
Console.WriteLine();

Music sandman = new Music("Песочный человек", "17 SEVENTEEN", 2022);
musicCollection.Albums.Add(sandman);

Console.WriteLine($"Количество: {musicCollection.Albums.Count}");

if (musicCollection.Albums.Count > 0) {
    Console.WriteLine($"Первый альбом: {musicCollection.Albums[0]} | Последний: {musicCollection.Albums[musicCollection.Albums.Count - 1]}");
}

counter = 1;
foreach (Music album in musicCollection.Albums) {
    Console.WriteLine($"=== АЛЬБОМ {counter} ===");
    Console.WriteLine(album.GetInfo());
    Console.WriteLine();
    counter++;
}

int musicAfter2024 = 0;
foreach (Music album in musicCollection.Albums) {
    if (album.Year > 2024) {
        musicAfter2024++;
    }
}
Console.WriteLine($"Альбомов, вышедших после 2024: {musicAfter2024}");

sandman.AddRating(5);
Console.WriteLine($"Количество оценок альбома {sandman.Name} после добавления");
Console.WriteLine($"У самого объекта: {sandman.NumberOfRatings}");
Console.WriteLine($"В списке: {musicCollection.Albums[3].NumberOfRatings}");