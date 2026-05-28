using jnoboas6.Services;

namespace jnoboas6.Views;

public partial class vEstudiante : ContentPage
{
    private readonly EstudianteService _service = new();

    public vEstudiante()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var lista = await _service.GetEstudiantesAsync();
        colEstudiantes.ItemsSource = lista;
    }
}
