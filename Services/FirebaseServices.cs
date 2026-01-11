using Firebase.Database;
using Firebase.Database.Query;
using BethelWC.Components.Models;
using System.Diagnostics;

namespace BethelWC.Services
{
    public class FirebaseService
    {
        private readonly FirebaseClient _client;

        // 🔴 VERIFY THIS URL CAREFULLY
        private const string BaseUrl =
            "https://ministryapp-59e4f-default-rtdb.asia-southeast1.firebasedatabase.app/";

        public FirebaseService()
        {
            Debug.WriteLine("🔥 FirebaseService: Initializing");

            _client = new FirebaseClient(BaseUrl);

            Debug.WriteLine("🔥 FirebaseService: Client created");
        }

        // =======================
        // READ (DEBUG MODE)
        // =======================
        public async Task<List<MinistryPost>> GetPostsAsync()
        {
            Debug.WriteLine("📥 Firebase: GetPostsAsync START");

            try
            {
                var items = await _client
                    .Child("Posts")
                    .OnceAsync<MinistryPost>();

                Debug.WriteLine($"📥 Firebase: Retrieved {items.Count} items");

                var posts = items
                    .Select(x => x.Object)
                    .OrderByDescending(x => x.DatePosted)
                    .ToList();

                Debug.WriteLine("📥 Firebase: Mapping SUCCESS");

                return posts;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Firebase READ ERROR");
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);

                return new();
            }
        }

        // =======================
        // WRITE (DEBUG MODE)
        // =======================
        public async Task<bool> AddPostAsync(MinistryPost post)
        {
            Debug.WriteLine("📤 Firebase: AddPostAsync START");

            try
            {
                await _client
                    .Child("Posts")
                    .PostAsync(post);

                Debug.WriteLine("📤 Firebase: Post SUCCESS");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Firebase WRITE ERROR");
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);

                return false;
            }
        }

        public async Task<List<(string Key, MinistryPost Post)>> GetPostsWithKeysAsync()
        {
            System.Diagnostics.Debug.WriteLine("📥 Firebase: GetPostsWithKeysAsync START");

            try
            {
                var items = await _client
                    .Child("Posts")
                    .OnceAsync<MinistryPost>();

                System.Diagnostics.Debug.WriteLine(
                    $"📥 Firebase: Retrieved {items.Count} items (with keys)");

                return items
                    .Select(x => (x.Key, x.Object))
                    .OrderByDescending(x => x.Object.DatePosted)
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Firebase READ (with keys) ERROR");
                System.Diagnostics.Debug.WriteLine(ex.Message);

                return new();
            }
        }

        // =======================
        // DELETE (DEBUG MODE)
        // =======================
        public async Task<bool> DeletePostAsync(string key)
        {
            Debug.WriteLine($"🗑 Firebase: Delete START (Key={key})");

            try
            {
                await _client
                    .Child("Posts")
                    .Child(key)
                    .DeleteAsync();

                Debug.WriteLine("🗑 Firebase: Delete SUCCESS");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Firebase DELETE ERROR");
                Debug.WriteLine(ex.Message);
                Debug.WriteLine(ex.StackTrace);

                return false;
            }
        }
    }
}
