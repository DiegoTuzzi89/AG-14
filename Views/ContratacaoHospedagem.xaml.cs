namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    private readonly List<Models.Suite> suites =
    [
        new("Suíte Econômica", 90m, 45m),
        new("Suíte Standard", 140m, 70m),
        new("Suíte Luxo", 210m, 105m),
    ];

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        pck_quarto.ItemsSource = suites;
        pck_quarto.ItemDisplayBinding = new Binding(nameof(Models.Suite.Nome));
        pck_quarto.SelectedIndex = 0;

        dtpck_checkin.Date = DateTime.Today;
        dtpck_checkout.Date = DateTime.Today.AddDays(1);
        dtpck_checkout.MinimumDate = DateTime.Today.AddDays(1);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (pck_quarto.SelectedItem is not Models.Suite suiteSelecionada)
        {
            await DisplayAlertAsync("Atenção", "Selecione uma acomodação.", "OK");
            return;
        }

        var checkIn = dtpck_checkin.Date ?? DateTime.Today;
        var checkOut = dtpck_checkout.Date ?? checkIn.AddDays(1);

        if (checkOut <= checkIn)
        {
            await DisplayAlertAsync("Atenção", "Check-out deve ser após o check-in.", "OK");
            dtpck_checkout.Date = checkIn.AddDays(1);
            return;
        }

        var hospedagem = new Models.Hospedagem
        {
            Suite = suiteSelecionada,
            Adultos = (int)stp_adultos.Value,
            Criancas = (int)stp_criancas.Value,
            CheckIn = checkIn,
        };

        try
        {
            hospedagem.CheckOut = checkOut;
        }
        catch (ArgumentException ex)
        {
            await DisplayAlertAsync("Atenção", ex.Message, "OK");
            dtpck_checkout.Date = checkIn.AddDays(1);
            return;
        }

        await Navigation.PushAsync(new HospedagemContratada
        {
            BindingContext = hospedagem
        });
    }

    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        var checkIn = dtpck_checkin.Date ?? DateTime.Today;
        dtpck_checkout.MinimumDate = checkIn.AddDays(1);

        var checkOut = dtpck_checkout.Date ?? checkIn.AddDays(1);
        if (checkOut <= checkIn)
            dtpck_checkout.Date = checkIn.AddDays(1);
    }

    private void dtpck_checkout_DateSelected(object sender, DateChangedEventArgs e)
    {
        var checkIn = dtpck_checkin.Date ?? DateTime.Today;
        var checkOut = dtpck_checkout.Date ?? checkIn.AddDays(1);
        if (checkOut <= checkIn)
            dtpck_checkout.Date = checkIn.AddDays(1);
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }
}
