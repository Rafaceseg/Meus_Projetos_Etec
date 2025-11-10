using System;
using System.ComponentModel;

namespace AppEventos.Models;

public class Evento : INotifyPropertyChanged
{
    private string _nome = string.Empty;
    private DateTime _dataInicio = DateTime.Today;
    private DateTime _dataTermino = DateTime.Today;
    private int _numeroParticipantes = 0;
    private string _local = string.Empty;
    private double _custoPorParticipante = 0.0;

    public string Nome
    {
        get => _nome;
        set { if (_nome != value) { _nome = value; OnPropertyChanged(nameof(Nome)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    public DateTime DataInicio
    {
        get => _dataInicio;
        set { if (_dataInicio != value) { _dataInicio = value; OnPropertyChanged(nameof(DataInicio)); OnPropertyChanged(nameof(DuracaoEmDias)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    public DateTime DataTermino
    {
        get => _dataTermino;
        set { if (_dataTermino != value) { _dataTermino = value; OnPropertyChanged(nameof(DataTermino)); OnPropertyChanged(nameof(DuracaoEmDias)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    public int NumeroParticipantes
    {
        get => _numeroParticipantes;
        set { if (_numeroParticipantes != value) { _numeroParticipantes = Math.Max(0, value); OnPropertyChanged(nameof(NumeroParticipantes)); OnPropertyChanged(nameof(CustoTotal)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    public string Local
    {
        get => _local;
        set { if (_local != value) { _local = value; OnPropertyChanged(nameof(Local)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    public double CustoPorParticipante
    {
        get => _custoPorParticipante;
        set { if (Math.Abs(_custoPorParticipante - value) > double.Epsilon) { _custoPorParticipante = Math.Max(0, value); OnPropertyChanged(nameof(CustoPorParticipante)); OnPropertyChanged(nameof(CustoTotal)); OnPropertyChanged(nameof(PodeCalcular)); OnPropertyChanged(nameof(ResumoValido)); } }
    }

    // Calculados
    public int DuracaoEmDias
    {
        get
        {
            var diff = (DataTermino.Date - DataInicio.Date);
            if (diff.TotalDays < 0) return 0;
            return (int)Math.Ceiling(diff.TotalDays == 0 ? 1 : diff.TotalDays + 1);
        }
    }

    public double CustoTotal => NumeroParticipantes * CustoPorParticipante;

    public bool ResumoValido =>
        !string.IsNullOrWhiteSpace(Nome) &&
        !string.IsNullOrWhiteSpace(Local) &&
        DataTermino.Date >= DataInicio.Date &&
        NumeroParticipantes >= 0 &&
        CustoPorParticipante >= 0;

    public bool PodeCalcular => ResumoValido;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
