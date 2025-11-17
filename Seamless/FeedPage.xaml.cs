using Seamless.Models;
using System.Net.Http.Json;

namespace Seamless
{
    public partial class FeedPage : ContentPage
    {

        private readonly HttpClient _httpClient = new HttpClient();

        public FeedPage()
        {
            InitializeComponent();
        }

       
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadFeedAsync();
        }

        private async Task LoadFeedAsync()
        {
           
            //  fake list of image posts to test UI
            var fakePosts = new List<ImagePost>
            {
               new ImagePost { ImageUrl = "https://picsum.photos/500/600", Description = "My first post!", Height = 300, Username = "FashionFan", UserProfileImageUrl = "https://picsum.photos/id/237/50/50" },
    new ImagePost { ImageUrl = "https://picsum.photos/500/800", Description = "Loving this look.", Height = 450, Username = "StyleMaven", UserProfileImageUrl = "https://picsum.photos/id/238/50/50" },
    new ImagePost { ImageUrl = "https://picsum.photos/500/700", Description = "What do you all think?", Height = 350, Username = "OOTD_Queen", UserProfileImageUrl = "https://picsum.photos/id/239/50/50" },
    new ImagePost { ImageUrl = "https://picsum.photos/500/750", Description = "New find.", Height = 400, Username = "TrendSetter", UserProfileImageUrl = "https://picsum.photos/id/240/50/50" },
    new ImagePost { ImageUrl = "https://picsum.photos/500/500", Description = "Simple and clean.", Height = 250, Username = "Minimalist", UserProfileImageUrl = "https://picsum.photos/id/241/50/50" },
    new ImagePost { ImageUrl = "https://picsum.photos/500/650", Description = "Street style.", Height = 380, Username = "UrbanExplorer", UserProfileImageUrl = "https://picsum.photos/id/242/50/50" },
            };

            // Set the CollectionView's source to  fake list
            FeedCollectionView.ItemsSource = fakePosts;
        }

        //  "Upload" button click
        private async void OnUploadClicked(object sender, EventArgs e)
        {
            // This uses the route registered in AppShell.xaml.cs
            await Shell.Current.GoToAsync(nameof(UploadPage));
        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {

        }
        private async void OnItemTapped(object sender, TappedEventArgs e)
        {
            // 1. Get the "Post" data that was tapped
            var tappedItem = (VisualElement)sender;
            var post = (ImagePost)tappedItem.BindingContext;

            if (post == null)
                return;

            // 2. Navigate to the Detail Page, passing the "Post" object

            await Shell.Current.GoToAsync(nameof(ImageDetailPage), new Dictionary<string, object>
    {
        { "Post", post }
    });
        }
    }
}