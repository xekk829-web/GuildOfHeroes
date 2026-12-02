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

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());

Console.WriteLine();
Console.WriteLine("--------------------------------");
Console.WriteLine("ДОПОЛНИТЕЛЬНЫЕ ЗАДАНИЯ");
Console.WriteLine("--------------------------------");
Console.WriteLine();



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

Console.WriteLine();
Console.WriteLine("Практическая №6");
Console.WriteLine();

MusicReview falseReview = new MusicReview(101, 5);
Console.WriteLine($"Попытка выставить оценку несуществующему альбому: {falseReview.TrySetRate()}");

MusicReview fakeReview = new MusicReview(101, 10);
Console.WriteLine($"Попытка выставить неправильную оценку: {fakeReview.TrySetAlbum(shqcore)}");
Console.WriteLine();

Music undertale = new Music("Undertale Soundtrack", "Toby Fox", 2015);
musicCollection.AddAlbum(undertale);

Console.WriteLine("Альбом до выставления оценки:");
Console.WriteLine(undertale.GetInfo());
Console.WriteLine();

MusicReview review = new MusicReview(102, 5);
review.TrySetAlbum(undertale);
review.TrySetRate();

Console.WriteLine("Альбом после выставления оценки:");
Console.WriteLine(undertale.GetInfo());
Console.WriteLine();
Console.WriteLine("Альбом в контейнере после выставления оценки:");

Music? undertaleFromColletion = musicCollection.FindAlbum("Undertale Soundtrack", "Toby Fox");

if (undertaleFromColletion != null) {
    Console.WriteLine(undertaleFromColletion.GetInfo());
}