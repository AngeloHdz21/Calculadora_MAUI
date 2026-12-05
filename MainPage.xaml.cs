using System.Globalization;

namespace MiPrimeraVez
{
    public partial class MainPage : ContentPage
    {
        private double primerNumero = 0;
        private string operacion = string.Empty;
        private string segundoNumeroTexto = string.Empty;
        private bool esNuevoNumero = true;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnNumeroClicked(object? sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                string digito = boton.Text;

                if (string.IsNullOrEmpty(operacion))
                {
                    if (esNuevoNumero || lblPantalla.Text == "0" || lblPantalla.Text == "Error")
                    {
                        lblPantalla.Text = digito;
                        esNuevoNumero = false;
                    }
                    else
                    {
                        lblPantalla.Text += digito;
                    }
                }
                else
                {
                    if (segundoNumeroTexto == "0")
                    {
                        segundoNumeroTexto = digito;
                    }
                    else
                    {
                        segundoNumeroTexto += digito;
                    }

                    lblPantalla.Text = $"{primerNumero} {operacion} {segundoNumeroTexto}";
                }
            }
        }

        private void OnPuntoClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operacion))
            {
                if (esNuevoNumero || lblPantalla.Text == "Error")
                {
                    lblPantalla.Text = "0.";
                    esNuevoNumero = false;
                }
                else if (!lblPantalla.Text.Contains('.'))
                {
                    lblPantalla.Text += ".";
                }
            }
            else
            {
                if (string.IsNullOrEmpty(segundoNumeroTexto))
                {
                    segundoNumeroTexto = "0.";
                }
                else if (!segundoNumeroTexto.Contains('.'))
                {
                    segundoNumeroTexto += ".";
                }

                lblPantalla.Text = $"{primerNumero} {operacion} {segundoNumeroTexto}";
            }
        }

        private void OnOperacionClicked(object? sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                if (string.IsNullOrEmpty(operacion))
                {
                    if (double.TryParse(lblPantalla.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
                    {
                        primerNumero = valor;
                        operacion = boton.Text;
                        segundoNumeroTexto = string.Empty;
                        lblPantalla.Text = $"{primerNumero} {operacion} ";
                        esNuevoNumero = false;
                    }
                }
                else if (string.IsNullOrEmpty(segundoNumeroTexto))
                {
                    operacion = boton.Text;
                    lblPantalla.Text = $"{primerNumero} {operacion} ";
                }
                else
                {
                    if (Calcular())
                    {
                        operacion = boton.Text;
                        segundoNumeroTexto = string.Empty;
                        lblPantalla.Text = $"{primerNumero} {operacion} ";
                    }
                }
            }
        }

        private void OnIgualClicked(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operacion) || string.IsNullOrEmpty(segundoNumeroTexto))
                return;

            if (Calcular())
            {
                operacion = string.Empty;
                segundoNumeroTexto = string.Empty;
            }
        }

        private bool Calcular()
        {
            if (double.TryParse(segundoNumeroTexto.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double segundoNumero))
            {
                if (operacion == "÷" && segundoNumero == 0)
                {
                    lblPantalla.Text = "Error";
                    DisplayAlert("Error", "No es posible dividir para cero.", "Aceptar");
                    operacion = string.Empty;
                    segundoNumeroTexto = string.Empty;
                    esNuevoNumero = true;
                    return false;
                }

                double resultado = 0;
                switch (operacion)
                {
                    case "+":
                        resultado = primerNumero + segundoNumero;
                        break;
                    case "-":
                        resultado = primerNumero - segundoNumero;
                        break;
                    case "×":
                        resultado = primerNumero * segundoNumero;
                        break;
                    case "÷":
                        resultado = primerNumero / segundoNumero;
                        break;
                }

                lblPantalla.Text = resultado.ToString(CultureInfo.InvariantCulture);
                primerNumero = resultado;
                esNuevoNumero = true;
                return true;
            }

            return false;
        }

        private void OnLimpiarClicked(object? sender, EventArgs e)
        {
            primerNumero = 0;
            operacion = string.Empty;
            segundoNumeroTexto = string.Empty;
            esNuevoNumero = true;
            lblPantalla.Text = "0";
        }
    }
}
