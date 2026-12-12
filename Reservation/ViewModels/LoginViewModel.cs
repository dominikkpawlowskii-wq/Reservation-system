namespace Reservation.ViewModels
{
    public partial class LoginViewModel(ISecureStorage secureStorage, IConnectivity connectivity, AccountInfo accountInfo,
        IReservationHttpClient reservationHttpClient)
        : BaseViewModel
    {
        [ObservableProperty]
        public partial string? Email { get; set; }
        [ObservableProperty]
        public partial string? Password { get; set; }
        [ObservableProperty]
        public partial bool InvalidEmail { get; set; }

        [RelayCommand]
        private  async Task GoToRegisterPage()
        {
            await Shell.Current.GoToAsync(nameof(RegisterPage), true);
        }
        [RelayCommand]
        private async Task GoToBackPage()
        {
            await Shell.Current.GoToAsync($"//{nameof(TitlePage)}", true);
        }

        [RelayCommand]
        private async Task Login()
        {
            if(IsBusy)
            {
                return;
            }

            try
            {
                IsBusy = true;

                if (!CheckFormatEmail(Email!))
                {
                    InvalidEmail = true;
                    IsActive = false;
                    return;
                }

                InvalidEmail = false;

                if (connectivity.NetworkAccess == NetworkAccess.Internet)
                {
                    var authenticationDTO = new AuthenticationDTO(Email ?? "", Password ?? "");

                    TokensDTO tokensDTO = await reservationHttpClient.Login(authenticationDTO);
                    
                    if(tokensDTO is not null)
                    {
                        await Task.WhenAll(secureStorage!.SetAsync(nameof(tokensDTO.AccessToken), tokensDTO.AccessToken),
                            secureStorage!.SetAsync(nameof(tokensDTO.RefreshToken), tokensDTO.RefreshToken));

                        var accountDTO = await reservationHttpClient.GetAccount(tokensDTO.AccessToken);

                        accountInfo.Id = accountDTO.Id;
                        accountInfo.Email = accountDTO.Email;
                        accountInfo.FirstName = accountDTO.FirstName;
                        accountInfo.LastName = accountDTO.LastName;
                        accountInfo.NumberOfPoints = accountDTO.NumberOfPoints;
                        accountInfo.Telephone = accountDTO.Telephone;

                        await Shell.Current.GoToAsync($"//mainApp/search", true);
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("Nie udało się", "Niepoprawny email lub hasło! spróbuj ponownie.", "Ok");
                    }
                }
                else
                {
                    IsBusy = false;
                    await Shell.Current.DisplayAlertAsync("Brak internetu", "Brak połączenia z internetem! Włącz internet na urządzeniu.", "Ok");
                    return;
                }
            }
            catch (HttpRequestException ex)
            {
                await Shell.Current.DisplayAlertAsync("Nie udało się", $"{ex.InnerException!.Message}", "Ok");
            }
            finally
            {
                IsBusy = false;

            }
        }
                

        partial void OnEmailChanged(string? value)
        {
            UpdateButton();
        }
        partial void OnPasswordChanged(string? value)
        {
            UpdateButton();
        }

        public void UpdateButton()
        {
            if(string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                IsActive = false;
            }
            else if(!string.IsNullOrEmpty(Email) && !string.IsNullOrEmpty(Password))
            {
                IsActive = true;
            }
            
        }

        private static bool CheckFormatEmail(string email)
        {
            string regex = @"^[^@\s]+@[^@\s]+\.(com|net|org|gov)$";
            return Regex.IsMatch(email, regex, RegexOptions.IgnoreCase);
        }

        
    }
}
