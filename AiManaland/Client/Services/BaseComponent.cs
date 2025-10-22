using Blazored.LocalStorage;
using Domain.Enum;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.Security.Claims;
using static System.Net.WebRequestMethods;
namespace Client.Services
{
    public class BaseComponent : ComponentBase
    {
        // property injection با [Inject] بهترین روش توی Components هست
        [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;
        //[Inject] NavigationManager Navigation { get; set; } = default!;

        [Inject] protected HttpClient Http { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;
        [Inject] protected ILocalStorageService _localStorage { get; set; } = default!;

        [Inject] protected AuthenticationStateProvider AuthStateProvider { get; set; } = default!;
        [Inject] protected UserContextService UserContext { get; set; } = default!;

        
        // متد یا پراپرتی‌های کمکی که همه‌ی فرزندان می‌تونن استفاده کنن
        protected void GoHome() => Navigation.NavigateTo("/");
        public ToastType toastType = ToastType.Warning;


        private string? role;
        private string? name;
        private string? idCode;
        string baseUrl = "https://localhost:7224";

        protected string SetImgRoom(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return string.Empty;

            return $"{baseUrl}/uploadsImageRoom/{fileName}";
        }

        protected override async Task OnInitializedAsync()
        {
            await UserContext.InitializeAsync();
            await base.OnInitializedAsync();
        }
    }
}
