using Google.Cloud.Firestore;
using SamTracks.Models;

namespace SamTracks.Services
{
    // ─── Product Service ───────────────────────────────────────────────────────
    public class ProductService
    {
        private readonly FirestoreService _fs;
        private readonly StorageService _storage;
        private const string Col = "products";

        public ProductService(FirestoreService fs, StorageService storage)
        {
            _fs = fs;
            _storage = storage;
        }

        public Task<List<Product>> GetAllAsync() =>
            _fs.GetCollectionAsync<Product>(Col, "CreatedAt", descending: true);

        public Task<Product?> GetByIdAsync(string id) =>
            _fs.GetDocumentAsync<Product>(Col, id);

        public async Task<string> CreateAsync(ProductFormModel form)
        {
            var imageUrls = await _storage.UploadMultipleAsync(form.NewImages, "products");
            var product = new Product
            {
                Name = form.Name,
                Condition = form.Condition,
                BatteryPercent = form.BatteryPercent,
                Price = form.Price,
                Description = form.Description,
                Storage = form.Storage,
                Color = form.Color,
                IsAvailable = form.IsAvailable,
                ImageUrls = imageUrls,
                CreatedAt = Timestamp.GetCurrentTimestamp()
            };
            return await _fs.AddDocumentAsync(Col, product);
        }

        public async Task UpdateAsync(ProductFormModel form)
        {
            var newUrls = await _storage.UploadMultipleAsync(form.NewImages, "products");
            var allUrls = form.ExistingImageUrls.Concat(newUrls).ToList();

            await _fs.UpdateDocumentAsync(Col, form.Id, new Dictionary<string, object>
            {
                ["Name"] = form.Name,
                ["Condition"] = form.Condition,
                ["BatteryPercent"] = form.BatteryPercent,
                ["Price"] = (double)form.Price,
                ["Description"] = form.Description,
                ["Storage"] = form.Storage,
                ["Color"] = form.Color,
                ["IsAvailable"] = form.IsAvailable,
                ["ImageUrls"] = allUrls
            });
        }

        public async Task DeleteAsync(string id)
        {
            var p = await GetByIdAsync(id);
            if (p != null)
                foreach (var url in p.ImageUrls)
                    await _storage.DeleteFileAsync(url);
            await _fs.DeleteDocumentAsync(Col, id);
        }

        public async Task DeleteImageAsync(string productId, string imageUrl)
        {
            var p = await GetByIdAsync(productId);
            if (p == null) return;
            p.ImageUrls.Remove(imageUrl);
            await _fs.UpdateDocumentAsync(Col, productId, new Dictionary<string, object>
            {
                ["ImageUrls"] = p.ImageUrls
            });
            await _storage.DeleteFileAsync(imageUrl);
        }
    }

    // ─── Review Service ────────────────────────────────────────────────────────
    public class ReviewService
    {
        private readonly FirestoreService _fs;
        private const string Col = "reviews";

        public ReviewService(FirestoreService fs) { _fs = fs; }

        public Task<List<Review>> GetApprovedAsync() =>
            _fs.GetCollectionAsync<Review>(Col, "CreatedAt", descending: true);

        public async Task<List<Review>> GetOnlyApprovedAsync()
        {
            var all = await GetApprovedAsync();
            return all.Where(r => r.IsApproved).ToList();
        }

        public Task<List<Review>> GetAllAsync() =>
            _fs.GetCollectionAsync<Review>(Col, "CreatedAt", descending: true);

        public async Task<string> SubmitAsync(ReviewFormModel form)
        {
            var review = new Review
            {
                Name = form.Name,
                Rating = form.Rating,
                Text = form.Text,
                IsApproved = false,
                CreatedAt = Timestamp.GetCurrentTimestamp()
            };
            return await _fs.AddDocumentAsync(Col, review);
        }

        public Task ApproveAsync(string id) =>
            _fs.UpdateDocumentAsync(Col, id, new Dictionary<string, object> { ["IsApproved"] = true });

        public Task DeleteAsync(string id) =>
            _fs.DeleteDocumentAsync(Col, id);
    }

    // ─── Team Service ──────────────────────────────────────────────────────────
    public class TeamService
    {
        private readonly FirestoreService _fs;
        private readonly StorageService _storage;
        private const string Col = "team";

        public TeamService(FirestoreService fs, StorageService storage)
        {
            _fs = fs;
            _storage = storage;
        }

        public Task<List<TeamMember>> GetAllAsync() =>
            _fs.GetCollectionAsync<TeamMember>(Col, "SortOrder");

        public Task<TeamMember?> GetByIdAsync(string id) =>
            _fs.GetDocumentAsync<TeamMember>(Col, id);

        public async Task<string> CreateAsync(TeamMemberFormModel form)
        {
            var imageUrl = form.NewImage != null
                ? await _storage.UploadFileAsync(form.NewImage, "team")
                : string.Empty;

            var member = new TeamMember
            {
                Name = form.Name,
                Role = form.Role,
                Bio = form.Bio,
                ImageUrl = imageUrl,
                SortOrder = form.SortOrder
            };
            return await _fs.AddDocumentAsync(Col, member);
        }

        public async Task UpdateAsync(TeamMemberFormModel form)
        {
            var imageUrl = form.ExistingImageUrl;
            if (form.NewImage != null)
            {
                if (!string.IsNullOrEmpty(form.ExistingImageUrl))
                    await _storage.DeleteFileAsync(form.ExistingImageUrl);
                imageUrl = await _storage.UploadFileAsync(form.NewImage, "team");
            }

            await _fs.UpdateDocumentAsync(Col, form.Id, new Dictionary<string, object>
            {
                ["Name"] = form.Name,
                ["Role"] = form.Role,
                ["Bio"] = form.Bio,
                ["ImageUrl"] = imageUrl,
                ["SortOrder"] = form.SortOrder
            });
        }

        public async Task DeleteAsync(string id)
        {
            var m = await GetByIdAsync(id);
            if (m != null && !string.IsNullOrEmpty(m.ImageUrl))
                await _storage.DeleteFileAsync(m.ImageUrl);
            await _fs.DeleteDocumentAsync(Col, id);
        }
    }

    // ─── Contact Service ───────────────────────────────────────────────────────
    public class ContactService
    {
        private readonly FirestoreService _fs;
        private const string Col = "contact";

        public ContactService(FirestoreService fs) { _fs = fs; }

        public Task<ContactDetails?> GetAsync() =>
            _fs.GetFirstDocumentAsync<ContactDetails>(Col);

        public async Task SaveAsync(ContactDetails details)
        {
            if (string.IsNullOrEmpty(details.Id))
                await _fs.AddDocumentAsync(Col, details);
            else
                await _fs.SetDocumentAsync(Col, details.Id, details);
        }
    }

    // ─── Hero Service ──────────────────────────────────────────────────────────
    public class HeroService
    {
        private readonly FirestoreService _fs;
        private readonly StorageService _storage;
        private const string Col = "hero";

        public HeroService(FirestoreService fs, StorageService storage)
        {
            _fs = fs;
            _storage = storage;
        }

        public Task<HeroContent?> GetAsync() =>
            _fs.GetFirstDocumentAsync<HeroContent>(Col);

        public async Task SaveAsync(HeroFormModel form)
        {
            var imageUrl = form.ExistingImageUrl;
            if (form.NewImage != null)
            {
                if (!string.IsNullOrEmpty(form.ExistingImageUrl))
                    await _storage.DeleteFileAsync(form.ExistingImageUrl);
                imageUrl = await _storage.UploadFileAsync(form.NewImage, "hero");
            }

            var hero = new HeroContent
            {
                Id = form.Id,
                Headline = form.Headline,
                SubHeadline = form.SubHeadline,
                CtaText = form.CtaText,
                ImageUrl = imageUrl,
                TrackingTagline = form.TrackingTagline
            };

            if (string.IsNullOrEmpty(form.Id))
                await _fs.AddDocumentAsync(Col, hero);
            else
                await _fs.SetDocumentAsync(Col, form.Id, hero);
        }
    }

    // ─── Tracking Price Service ────────────────────────────────────────────────
    public class TrackingPriceService
    {
        private readonly FirestoreService _fs;
        private const string Col = "trackingPrice";

        public TrackingPriceService(FirestoreService fs) { _fs = fs; }

        public Task<TrackingPrice?> GetAsync() =>
            _fs.GetFirstDocumentAsync<TrackingPrice>(Col);

        public async Task SaveAsync(TrackingPrice price)
        {
            if (string.IsNullOrEmpty(price.Id))
                await _fs.AddDocumentAsync(Col, price);
            else
                await _fs.SetDocumentAsync(Col, price.Id, price);
        }
    }
}
