public class MusicCollection {
    private List<Music> _albums = new List<Music>();
    public string Name { get; private set; }
    public MusicCollection(string name) {
        Name = name;
    }

    public int AlbumCount() {
        return _albums.Count;
    }

    public bool AddAlbum(Music album) {
        if (FindAlbum(album.Name, album.Artist) != null) {
            return false;
        }

        _albums.Add(album);
        return true;
    }

    public bool RemoveAlbum(string name, string artist) {
        Music? music = FindAlbum(name, artist);
        if (music == null) {
            return false;
        }
        return _albums.Remove(music);
    }

    public List<Music> GetAlbums() {
        List<Music> albums = new List<Music>();
        foreach (Music album in _albums) {
            albums.Add(album);
        }
        return albums;
    }

    public List<Music>? FindAlbumsByName(string name) {
        if (_albums.Count == 0) {
            return null;
        }

        List<Music> finded = new List<Music>();
        string searchName = name.Trim();

        foreach (Music album in _albums) {
            if (string.Equals(album.Name, searchName, StringComparison.OrdinalIgnoreCase)) {
                finded.Add(album);
            }
        }
        return finded.Count > 0 ? finded : null;
    }

    public List<Music>? FindAlbumsByArtist(string artist) {
        if (_albums.Count == 0) {
            return null;
        }

        List<Music> finded = new List<Music>();
        string searchArtist = artist.Trim();

        foreach (Music album in _albums) {
            if (string.Equals(album.Artist, searchArtist, StringComparison.OrdinalIgnoreCase)) {
                finded.Add(album);
            }
        }
        return finded.Count > 0 ? finded : null;
    }

    public Music? FindAlbum(string name, string artist) {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(artist)) {
            return null;
        }

        string searchName = name.Trim();
        string searchArtist = artist.Trim();

        foreach (Music album in _albums) {
            if (string.Equals(album.Name, searchName, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(album.Artist, searchArtist, StringComparison.OrdinalIgnoreCase)) {
                return album;
            }
        }
        return null;
    }

    public int CountNewest(int minimumYear) {
        int counter = 0;
        foreach (Music album in _albums) {
            if (album.Year >= minimumYear) {
                counter++;
            }
        }
        return counter;
    }
}