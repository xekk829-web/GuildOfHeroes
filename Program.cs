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

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine();
Console.WriteLine(sergey.GetInfo());
Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, назначено: {board.CountByStatus(QuestStatus.Assigned)}, выполнено: {board.CountByStatus(QuestStatus.Completed)}, отменено: {board.CountByStatus(QuestStatus.Cancelled)}");
Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
Console.WriteLine($"Ярослав сейчас: {(yaroslavQuest != null ? $"№{yaroslavQuest.Id}: «{yaroslavQuest.Title}»" : "свободен")}");
Quest? sergeyQuest = board.FindActiveQuest("Сергей");
Console.WriteLine($"Сергей сейчас: {(sergeyQuest != null ? $"№{sergeyQuest.Id}: «{sergeyQuest.Title}»" : "свободен")}");

Console.WriteLine();
Console.WriteLine("--------------------------------");
Console.WriteLine("ДОПОЛНИТЕЛЬНЫЕ ЗАДАНИЯ");
Console.WriteLine("--------------------------------");
Console.WriteLine();

List<Quest> sergeyQuests = board.GetQuestsOf("Сергей");
Console.WriteLine("Все квесты Сергея:");
foreach (Quest quest in sergeyQuests) {
    Console.WriteLine($"№{quest.Id} «{quest.Title}», статус: {quest.GetStatusText()}");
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

Console.WriteLine();
Console.WriteLine("Практическая №7");
Console.WriteLine();

Reviews reviews = new Reviews(musicCollection);

reviews.AddReview(new MusicReview(111, 5));
reviews.AddReview(new MusicReview(112, 4));
reviews.AddReview(new MusicReview(113, 5));

Console.WriteLine($"Начать писать рецензию на Shqcore (id: 111): {reviews.TrySetAlbum(111, "Shqcore", "Sqwore")}");
Console.WriteLine($"Начать писать рецензию на Shqcore (id: 112): {reviews.TrySetAlbum(112, "Shqcore", "Sqwore")}");
Console.WriteLine($"Отмена оценки Shqcore (id 111): {reviews.TryCancel(111)}");
Console.WriteLine($"Начать писать рецензию на Песочный человек (id: 113): {reviews.TrySetAlbum(113, "Песочный человек", "17 SEVENTEEN")}");
Console.WriteLine($"Завершить написание рецензии на Песочный человек (id:113): {reviews.TrySetRate(113)}");
Console.WriteLine($"Начать писать рецензию на Shqcore (id: 112): {reviews.TrySetAlbum(112, "Shqcore", "Sqwore")}");
Console.WriteLine($"Завершить написание рецензии на Shqcore (id:112): {reviews.TrySetRate(112)}");
Console.WriteLine();

Console.WriteLine("Альбомы после выставления оценки:");
Console.WriteLine(shqcore.GetInfo());
Console.WriteLine();
Console.WriteLine(sandman.GetInfo());