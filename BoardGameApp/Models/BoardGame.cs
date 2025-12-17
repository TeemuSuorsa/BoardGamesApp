using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace BoardGameApp.Models
{
    
    public partial class BoardGame : ObservableObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Designer { get; set; } = string.Empty;
        public string PlayerCount { get; set; } = string.Empty;
        public int Rating { get; set; } = 0;
        public int Complexity { get; set; } = 0;
        public string ImageUrl { get; set; } = string.Empty;
        

        [ObservableProperty]
        [property: JsonIgnore]
        private bool isExpanded;
    }
}