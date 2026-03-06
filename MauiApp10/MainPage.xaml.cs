using System;
using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel.Communication;
using System.Diagnostics;
using System.Reflection;


namespace MauiApp10
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnRegisterClicked(object sender, EventArgs e) {

           
            string email = EmailEntry.Text;
            string password = PasswordEntry.Text;



            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
  

            {

                await DisplayAlert("Błąd", "Wypełnij wszystkie pola", "OK");

                return;
            }
            Debug.WriteLine($"Rejestracja: email: {email}");
            await DisplayAlert("Sukces", "Zalogowano", "OK");
        }

       
    }
}
