using Google.Cloud.Firestore;

namespace SamTracks.Models
{
    // ─── Review ────────────────────────────────────────────────────────────────
    [FirestoreData]
    public class Review
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public int Rating { get; set; } // 1-5

        [FirestoreProperty]
        public string Text { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsApproved { get; set; } = false;

        [FirestoreProperty]
        public Timestamp CreatedAt { get; set; }
    }

    public class ReviewsViewModel
    {
        public List<Review> Reviews { get; set; } = new();
        public int TotalCount { get; set; }
        public double AverageRating { get; set; }
        public ReviewFormModel NewReview { get; set; } = new();
    }

    public class ReviewFormModel
    {
        public string Name { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
        public string Text { get; set; } = string.Empty;
    }

    // ─── Team Member ───────────────────────────────────────────────────────────
    [FirestoreData]
    public class TeamMember
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Role { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Bio { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ImageUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public int SortOrder { get; set; }
    }

    public class TeamMemberFormModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string ExistingImageUrl { get; set; } = string.Empty;
        public IFormFile? NewImage { get; set; }
        public int SortOrder { get; set; }
    }

    // ─── Contact Details ───────────────────────────────────────────────────────
    [FirestoreData]
    public class ContactDetails
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Email { get; set; } = string.Empty;

        [FirestoreProperty]
        public string WhatsApp { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Phone { get; set; } = string.Empty;

        [FirestoreProperty]
        public string OperatingHours { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Address { get; set; } = string.Empty;
    }

    // ─── Hero Content ──────────────────────────────────────────────────────────
    [FirestoreData]
    public class HeroContent
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Headline { get; set; } = string.Empty;

        [FirestoreProperty]
        public string SubHeadline { get; set; } = string.Empty;

        [FirestoreProperty]
        public string CtaText { get; set; } = string.Empty;

        [FirestoreProperty]
        public string ImageUrl { get; set; } = string.Empty;

        [FirestoreProperty]
        public string TrackingTagline { get; set; } = string.Empty;
    }

    public class HeroFormModel
    {
        public string Id { get; set; } = string.Empty;
        public string Headline { get; set; } = string.Empty;
        public string SubHeadline { get; set; } = string.Empty;
        public string CtaText { get; set; } = string.Empty;
        public string ExistingImageUrl { get; set; } = string.Empty;
        public IFormFile? NewImage { get; set; }
        public string TrackingTagline { get; set; } = string.Empty;
    }

    // ─── Tracking Price ────────────────────────────────────────────────────────
    [FirestoreData]
    public class TrackingPrice
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public double MonthlyPrice { get; set; }

        [FirestoreProperty]
        public double AnnualPrice { get; set; }

        [FirestoreProperty]
        public string Currency { get; set; } = "R";

        [FirestoreProperty]
        public List<string> Features { get; set; } = new();

        [FirestoreProperty]
        public string Note { get; set; } = string.Empty;
    }

    // ─── Admin Login ───────────────────────────────────────────────────────────
    public class AdminLoginModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
    }
}
