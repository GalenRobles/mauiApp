using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _temperaturaEntrada = "";
    private string _unidadOrigen = "Celsius (°C)";
    private string _unidadDestino = "Fahrenheit (°F)";
    private string _resultado = "--";
    private string _expresion = "";

    public MainViewModel()
    {
        Unidades = new ObservableCollection<string>
        {
            "Celsius (°C)",
            "Fahrenheit (°F)",
            "Kelvin (K)"
        };

        ConvertirCommand = new Command(AlConvertir);
        LimpiarCommand = new Command(AlLimpiar);
        IntercambiarCommand = new Command(AlIntercambiar);
    }

    public ObservableCollection<string> Unidades { get; }

    public string TemperaturaEntrada
    {
        get => _temperaturaEntrada;
        set
        {
            if (_temperaturaEntrada != value)
            {
                _temperaturaEntrada = value;
                OnPropertyChanged();
            }
        }
    }

    public string UnidadOrigen
    {
        get => _unidadOrigen;
        set
        {
            if (_unidadOrigen != value)
            {
                _unidadOrigen = value;
                OnPropertyChanged();
            }
        }
    }

    public string UnidadDestino
    {
        get => _unidadDestino;
        set
        {
            if (_unidadDestino != value)
            {
                _unidadDestino = value;
                OnPropertyChanged();
            }
        }
    }

    public string Resultado
    {
        get => _resultado;
        private set
        {
            if (_resultado != value)
            {
                _resultado = value;
                OnPropertyChanged();
            }
        }
    }

    public string Expresion
    {
        get => _expresion;
        private set
        {
            if (_expresion != value)
            {
                _expresion = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand ConvertirCommand { get; }
    public ICommand LimpiarCommand { get; }
    public ICommand IntercambiarCommand { get; }

    private static string Formatear(double valor)
        => double.IsNaN(valor) || double.IsInfinity(valor)
            ? "Error"
            : valor.ToString("G6", CultureInfo.InvariantCulture);

    private static string ObtenerSimbolo(string unidad) => unidad switch
    {
        "Celsius (°C)"    => "°C",
        "Fahrenheit (°F)" => "°F",
        "Kelvin (K)"      => "K",
        _                 => ""
    };

    private void AlConvertir()
    {
        if (string.IsNullOrWhiteSpace(TemperaturaEntrada) ||
            !double.TryParse(TemperaturaEntrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double valorEntrada))
        {
            Resultado = "Error";
            Expresion = "Ingresa una temperatura válida";
            return;
        }

        if (string.IsNullOrEmpty(UnidadOrigen) || string.IsNullOrEmpty(UnidadDestino))
        {
            Resultado = "Error";
            Expresion = "Selecciona ambas unidades";
            return;
        }

        double valorConvertido = Calcular(valorEntrada);
        string simboloOrigen = ObtenerSimbolo(UnidadOrigen);
        string simboloDestino = ObtenerSimbolo(UnidadDestino);

        Expresion = $"{Formatear(valorEntrada)} {simboloOrigen} =";
        Resultado = $"{Formatear(valorConvertido)} {simboloDestino}";
    }

    private double Calcular(double entrada)
    {
        double celsius = UnidadOrigen switch
        {
            "Celsius (°C)"    => entrada,
            "Fahrenheit (°F)" => (entrada - 32.0) * 5.0 / 9.0,
            "Kelvin (K)"      => entrada - 273.15,
            _                 => entrada
        };

        return UnidadDestino switch
        {
            "Celsius (°C)"    => celsius,
            "Fahrenheit (°F)" => (celsius * 9.0 / 5.0) + 32.0,
            "Kelvin (K)"      => celsius + 273.15,
            _                 => celsius
        };
    }

    private void AlLimpiar()
    {
        TemperaturaEntrada = "";
        Resultado = "--";
        Expresion = "";
    }

    private void AlIntercambiar()
    {
        (UnidadOrigen, UnidadDestino) = (UnidadDestino, UnidadOrigen);
        if (!string.IsNullOrWhiteSpace(TemperaturaEntrada))
            AlConvertir();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}