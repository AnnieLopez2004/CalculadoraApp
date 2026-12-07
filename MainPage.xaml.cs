namespace CalculadoraApp;

public partial class MainPage : ContentPage
{
    double numero1 = 0;
    string operacion = "";
    bool nuevoNumero = true;

    public MainPage()
    {
        InitializeComponent();
    }

    // Escribe el número presionado en la pantalla
    private void Numero_Clicked(object sender, EventArgs e)
    {
        Button boton = (Button)sender;

        if (nuevoNumero)
        {
            lblResultado.Text = boton.Text;
            nuevoNumero = false;
        }
        else
        {
            lblResultado.Text = lblResultado.Text + boton.Text;
        }
    }

    // Guarda el primer número y la operación
    private void Operacion_Clicked(object sender, EventArgs e)
    {
        Button boton = (Button)sender;

        numero1 = Convert.ToDouble(lblResultado.Text);
        operacion = boton.Text;
        lblOperacion.Text = numero1 + " " + operacion;
        nuevoNumero = true;
    }

    // Calcula el resultado
    private async void Igual_Clicked(object sender, EventArgs e)
    {
        if (operacion == "") return;

        double numero2 = Convert.ToDouble(lblResultado.Text);
        double resultado = 0;

        if (operacion == "+")
        {
            resultado = numero1 + numero2;
        }
        else if (operacion == "−")
        {
            resultado = numero1 - numero2;
        }
        else if (operacion == "×")
        {
            resultado = numero1 * numero2;
        }
        else if (operacion == "÷")
        {
            if (numero2 == 0)
            {
                await DisplayAlertAsync("Aviso", "No se puede dividir para 0", "OK");
                return;
            }
            resultado = numero1 / numero2;
        }

        lblOperacion.Text = numero1 + " " + operacion + " " + numero2 + " =";
        lblResultado.Text = resultado.ToString();
        nuevoNumero = true;
    }

    // Borra todo
    private void Limpiar_Clicked(object sender, EventArgs e)
    {
        numero1 = 0;
        operacion = "";
        lblOperacion.Text = "";
        lblResultado.Text = "0";
        nuevoNumero = true;
    }
}
