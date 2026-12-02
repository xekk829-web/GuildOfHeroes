public class MusicReview {
    public int Id { get; private set; }
    public int Rate { get; private set; }
    public Music? Album { get; private set; }
    public LoanStatus Status { get; private set; }

    public MusicReview(int id, int rate) {
        Id = id;
        Rate = rate;
        Album = null;
        Status = LoanStatus.Open;
    }

    public bool TrySetAlbum(Music album) {
        if (Status != LoanStatus.Open) {
            return false;
        }

        if (Album != null) {
            return false;
        }

        if (Rate < 1 || Rate > 5) {
            return false;
        }

        Album = album;
        Status = LoanStatus.Selected;
        return true;
    }

    public bool TrySetRate() {
        if (Status != LoanStatus.Selected) {
            return false;
        }

        if (Album == null) {
            return false;
        }

        Album.AddRating(Rate);
        Status = LoanStatus.Writed;
        return true;
    }

    public bool TryCancel() {
        if (Status != LoanStatus.Open && Status != LoanStatus.Selected) {
            return false;
        }

        Status = LoanStatus.Cancelled;
        return true;
    }
}