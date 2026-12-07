using System.Globalization;

namespace CalculadoraApp;

public partial class MainPage : ContentPage
{
    double primerNumero = 0;
    string operador = "";
    bool nuevoNumero = true;
    bool hayError = false;

    public MainPage()
    {
        InitializeComponent();
    }

    // Escribe un dígito en la pantalla
    private void Numero_Clicked(object sender, EventArgs e)
    {
        if (hayError) Limpiar();

        string digito = ((Button)sender).Text;

        if (nuevoNumero || lblResultado.Text == "0")
        {
            lblResultado.Text = digito;
            nuevoNumero = false;
        }
        else if (lblResultado.Text.Length < 15)
        {
            lblResultado.Text += digito;
        }
    }

    // Agrega el punto decimal (solo uno por número)
    private void Punto_Clicked(object sender, EventArgs e)
    {
        if (hayError) Limpiar();

        if (nuevoNumero)
        {
            lblResultado.Text = "0.";
            nuevoNumero = false;
        }
        else if (!lblResultado.Text.Contains('.'))
        {
            lblResultado.Text += ".";
        }
    }

    // Guarda el primer número y la operación elegida
    private void Operador_Clicked(object sender, EventArgs e)
    {
        if (hayError) return;

        // Si ya había una operación pendiente se resuelve primero (ej: 5 + 3 × ...)
        if (operador != "" && !nuevoNumero)
        {
            Calcular();
            if (hayError) return;
        }

        primerNumero = LeerPantalla();
        operador = ((Button)sender).Text;
        lblOperacion.Text = Formatear(primerNumero) + " " + operador;
        nuevoNumero = true;
    }

    private void Igual_Clicked(object sender, EventArgs e)
    {
        if (hayError || operador == "") return;

        double segundoNumero = LeerPantalla();
        lblOperacion.Text = Formatear(primerNumero) + " " + operador + " " + Formatear(segundoNumero) + " =";
        Calcular();
        operador = "";
    }

    // Realiza la operación entre el primer número y el que está en pantalla
    private void Calcular()
    {
        double segundoNumero = LeerPantalla();
        double resultado = 0;

        switch (operador)
        {
            case "+": resultado = primerNumero + segundoNumero; break;
            case "−": resultado = primerNumero - segundoNumero; break;
            case "×": resultado = primerNumero * segundoNumero; break;
            case "÷":
                if (segundoNumero == 0)
                {
                    MostrarError("No se puede dividir para 0");
                    return;
                }
                resultado = primerNumero / segundoNumero;
                break;
        }

        lblResultado.Text = Formatear(resultado);
        primerNumero = resultado;
        nuevoNumero = true;
    }

    private void Porcentaje_Clicked(object sender, EventArgs e)
    {
        if (hayError) return;

        double valor = LeerPantalla();

        // Con una suma o resta pendiente, el porcentaje se saca del primer número (ej: 200 + 10% = 220)
        if (operador == "+" || operador == "−")
            valor = primerNumero * valor / 100;
        else
            valor = valor / 100;

        lblResultado.Text = Formatear(valor);
        nuevoNumero = false;
    }

    private void CambiarSigno_Clicked(object sender, EventArgs e)
    {
        if (hayError || lblResultado.Text == "0") return;

        if (lblResultado.Text.StartsWith("-"))
            lblResultado.Text = lblResultado.Text.Substring(1);
        else
            lblResultado.Text = "-" + lblResultado.Text;
    }

    // Borra el último dígito
    private void Borrar_Clicked(object sender, EventArgs e)
    {
        if (hayError) { Limpiar(); return; }
        if (nuevoNumero) return;

        string texto = lblResultado.Text;
        texto = texto.Substring(0, texto.Length - 1);

        if (texto == "" || texto == "-")
            texto = "0";

        lblResultado.Text = texto;
    }

    private void Limpiar_Clicked(object sender, EventArgs e)
    {
        Limpiar();
    }

    private void Limpiar()
    {
        primerNumero = 0;
        operador = "";
        nuevoNumero = true;
        hayError = false;
        lblResultado.Text = "0";
        lblOperacion.Text = "";
        lblResultado.FontSize = 52;
    }

    private async void MostrarError(string mensaje)
    {
        hayError = true;
        operador = "";
        lblResultado.FontSize = 30;
        lblResultado.Text = "Error";
        await DisplayAlertAsync("Aviso", mensaje, "OK");
    }

    private double LeerPantalla()
    {
        return double.Parse(lblResultado.Text, CultureInfo.InvariantCulture);
    }

    // Muestra el número sin ceros de más (máximo 10 decimales)
    private string Formatear(double numero)
    {
        return Math.Round(numero, 10).ToString("0.##########", CultureInfo.InvariantCulture);
    }
}
