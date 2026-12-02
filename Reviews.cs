public class Reviews {
    private readonly MusicCollection _collection;
    private readonly List<MusicReview> _reviews = new List<MusicReview>();

    public Reviews(MusicCollection collection) {
        _collection = collection;
    }

    public MusicReview? FindReview(int revId) {
        foreach (MusicReview review in _reviews) {
            if (review.Id == revId) {
                return review;
            }
        }
        return null;
    }

    public bool AddReview(MusicReview review) {
        if (FindReview(review.Id) != null) {
            return false;
        }

        if (review.Status != LoanStatus.Open) {
            return false;
        }

        _reviews.Add(review);
        return true;
    }

    public bool IsSelected(Music album) {
        foreach (MusicReview review in _reviews) {
            if (review.Status == LoanStatus.Selected && review.Album == album) {
                return true;
            }
        }
        return false;
    }

    public bool TrySetAlbum(int revId, string albumName, string artist) {
        MusicReview? review = FindReview(revId);

        if (review == null) {
            return false;
        }

        Music? album = _collection.FindAlbum(albumName, artist);

        if (album == null) {
            return false;
        }

        if (IsSelected(album)) {
            return false;
        }

        return review.TrySetAlbum(album);
    }

    public bool TrySetRate(int revId) {
        MusicReview? review = FindReview(revId);

        if (review == null) {
            return false;
        }

        return review.TrySetRate();
    }

    public bool TryCancel(int revId) {
        MusicReview? review = FindReview(revId);

        if (review == null) {
            return false;
        }

        return review.TryCancel();
    }
}