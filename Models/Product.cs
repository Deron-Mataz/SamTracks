using Google.Cloud.Firestore;

namespace SamTracks.Models
{
    [FirestoreData]
    public class Product
    {
        public string Id { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Name { get; set; } = string.Empty;

        [FirestoreProperty]
        public string Condition { get; set; } = string.Empty; // New, Like New, Good, Fair

        [FirestoreProperty]
        public int BatteryPercent { get; set; }

        [FirestoreProperty]
        public double Price { get; set; }

        [FirestoreProperty]
        public string Description { get; set; } = string.Empty;

        [FirestoreProperty]
        public List<string> ImageUrls { get; set; } = new();

        [FirestoreProperty]
        public string Storage { get; set; } = string.Empty; // e.g. 128GB

        [FirestoreProperty]
        public string Color { get; set; } = string.Empty;

        [FirestoreProperty]
        public bool IsAvailable { get; set; } = true;

        [FirestoreProperty]
        public Timestamp CreatedAt { get; set; }
    }

    public class ProductViewModel
    {
        public List<Product> Products { get; set; } = new();
        public string SearchQuery { get; set; } = string.Empty;
        public double? MinPrice { get; set; }
        public double? MaxPrice { get; set; }
        public string WhatsAppNumber { get; set; } = string.Empty;
        public string WhatsAppMessage { get; set; } = string.Empty;
    }

    public class ProductFormModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public int BatteryPercent { get; set; }
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Storage { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public List<IFormFile> NewImages { get; set; } = new();
        public List<string> ExistingImageUrls { get; set; } = new();
    }
}
