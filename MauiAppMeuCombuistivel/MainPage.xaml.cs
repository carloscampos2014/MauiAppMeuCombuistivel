namespace MauiAppMeuCombuistivel;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void cmdCalcular(object sender, EventArgs e)
    {

        try
        {
            _ = double.TryParse(txtValorEtanol.Text, out double etanol);
            _ = double.TryParse(txtValorGasolina.Text, out double gasolina);

            string msg = "Compensa mais usar Etanol.";

            if (etanol <= (gasolina * 0.7))
            {
                msg = "Compensa mais usar Gasolina.";
            }

            DisplayAlertAsync("Resultado", msg, "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Erro", "Ocorreu um erro: " + ex.Message, "OK");
        }
    }
}
