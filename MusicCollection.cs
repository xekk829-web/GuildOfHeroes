public class MusicCollection {
    public string Name { get; private set; }
    public List<Music> Albums { get; private set; } = new List<Music>();

    public MusicCollection(string name) {
        Name = name;
    }
}