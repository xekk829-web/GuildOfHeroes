public class MusicReview {
    public int Id { get; private set; }
    public int Rate { get; private set; }
    public Music? Album { get; private set; }
    public bool IsReviewed { get; private set; }

    public MusicReview(int id, int rate) {
        Id = id;
        Rate = rate;
        Album = null;
        IsReviewed = false;
    }

    public bool TrySetAlbum(Music album) {
        if (IsReviewed) {
            return false;
        }

        if (Album != null) {
            return false;
        }

        if (Rate < 1 || Rate > 5) {
            return false;
        }

        Album = album;
        return true;
    }

    public bool TrySetRate() {
        if (IsReviewed) {
            return false;
        }

        if (Album == null) {
            return false;
        }

        Album.AddRating(Rate);
        IsReviewed = true;
        return true;
    }
}