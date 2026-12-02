using MauiApp.ViewModels;

namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage(MainViewModel viewModel)
	{
		InitializeComponent();
	}
	void OnOrdenar(object sender,EventArgs e)
	{
		string tamano="Mediana";
		int total=120;
        string nombre=txtNombre.Text;

		if(rbdChica.IsChecked)
		{
			tamano="Chica";
			total=80;
		}
		else if(rbdMediana.IsChecked)
		{
			tamano="Mediana";
			total=150;
		}
		else
		{
			tamano="Grande";
			total=200;
		}

		var extras=new List<string>();
		if(chkJamon.IsChecked) extras.Add("Jamon");
		if(chkPepperoni.IsChecked) extras.Add("Peperoni");
		if(chkChampinones.IsChecked) extras.Add("Champiñones");
        if(chkPina.IsChecked)extras.Add("Pina");
        if(chkBoneless.IsChecked)extras.Add("Boneless");
        if(chkTocino.IsChecked)extras.Add("Tocino");


		total+=extras.Count*10;
		lblResumen.Text=$"Orden Creada por {nombre}: {tamano} con {string.Join(", ",extras)}. Total: ${total}";

	}
void OnGuardarClicked(object? sender, EventArgs e)
{
    string nombre = txtNombre.Text?.Trim() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(nombre))
    {
        lblEstado.Text = "Escribe tu nombre primero.";
        return;
    }

    lblEstado.Text = $"Nombre guardado: {nombre}";
}
void OnLimpiarClicked(object? sender, EventArgs e)
    {
        txtNombre.Text="";
        chkJamon.IsChecked=false;
        chkBoneless.IsChecked=false;
        chkChampinones.IsChecked=false;
        chkPepperoni.IsChecked=false;
        chkPina.IsChecked=false;
        chkTocino.IsChecked=false;
        rbdChica.IsChecked=false;
        rbdMediana.IsChecked=false;
        rbdGrande.IsChecked=false;
        lblEstado.Text="";
        lblResumen.Text="";
        pckEntrega.SelectedIndex = -1;
    }

}
