using System.Globalization;

namespace CalculadoraApp;

public partial class MainPage : ContentPage
{
    double numero1;
    double numero2;

    public MainPage()
    {
        InitializeComponent();
    }

    private async void Sumar_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarNumeros()) return;
        MostrarResultado(F(numero1) + " + " + F(numero2), numero1 + numero2);
    }

    private async void Restar_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarNumeros()) return;
        MostrarResultado(F(numero1) + " − " + F(numero2), numero1 - numero2);
    }

    private async void Multiplicar_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarNumeros()) return;
        MostrarResultado(F(numero1) + " × " + F(numero2), numero1 * numero2);
    }

    private async void Dividir_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarNumeros()) return;

        if (numero2 == 0)
        {
            await DisplayAlertAsync("Aviso", "No se puede dividir para 0", "OK");
            return;
        }

        MostrarResultado(F(numero1) + " ÷ " + F(numero2), numero1 / numero2);
    }

    private async void Potencia_Clicked(object sender, EventArgs e)
    {
        if (!await ValidarNumeros()) return;
        MostrarResultado(F(numero1) + " ^ " + F(numero2), Math.Pow(numero1, numero2));
    }

    // La raíz cuadrada solo usa el Número 1
    private async void Raiz_Clicked(object sender, EventArgs e)
    {
        if (!ConvertirNumero(txtNumero1.Text, out numero1))
        {
            await DisplayAlertAsync("Aviso", "Ingrese un número válido en Número 1", "OK");
            return;
        }

        if (numero1 < 0)
        {
            await DisplayAlertAsync("Aviso", "No existe raíz cuadrada de un número negativo", "OK");
            return;
        }

        MostrarResultado("√" + F(numero1), Math.Sqrt(numero1));
    }

    private void Limpiar_Clicked(object sender, EventArgs e)
    {
        txtNumero1.Text = "";
        txtNumero2.Text = "";
        lblOperacion.Text = "";
        lblResultado.Text = "0";
        txtNumero1.Focus();
    }

    // Revisa que los dos campos tengan números válidos
    private async Task<bool> ValidarNumeros()
    {
        if (string.IsNullOrWhiteSpace(txtNumero1.Text) || string.IsNullOrWhiteSpace(txtNumero2.Text))
        {
            await DisplayAlertAsync("Aviso", "Ingrese los dos números", "OK");
            return false;
        }

        if (!ConvertirNumero(txtNumero1.Text, out numero1) || !ConvertirNumero(txtNumero2.Text, out numero2))
        {
            await DisplayAlertAsync("Aviso", "Solo se permiten números", "OK");
            return false;
        }

        return true;
    }

    // Convierte el texto a número (acepta punto o coma como decimal)
    private bool ConvertirNumero(string texto, out double numero)
    {
        numero = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;

        texto = texto.Trim().Replace(',', '.');
        return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out numero);
    }

    private void MostrarResultado(string operacion, double resultado)
    {
        lblOperacion.Text = operacion + " =";
        lblResultado.Text = F(resultado);
    }

    // Da formato al número sin ceros de más (máximo 6 decimales)
    private string F(double numero)
    {
        return Math.Round(numero, 6).ToString("0.######", CultureInfo.InvariantCulture);
    }
}
