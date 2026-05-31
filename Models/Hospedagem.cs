using System;

namespace MauiAppHotel.Models;

public sealed class Hospedagem
{
    private int adultos;
    private int criancas;
    private DateTime checkIn;
    private DateTime checkOut;

    public Hospedagem()
    {
        checkIn = DateTime.Today;
        checkOut = DateTime.Today.AddDays(1);
    }

    public Suite? Suite { get; set; }

    public string SuiteNome => Suite?.Nome ?? "—";

    public int Adultos
    {
        get => adultos;
        set
        {
            if (value < 0)
                throw new ArgumentException("Adultos não pode ser negativo.");
            adultos = value;
        }
    }

    public int Criancas
    {
        get => criancas;
        set
        {
            if (value < 0)
                throw new ArgumentException("Crianças não pode ser negativo.");
            criancas = value;
        }
    }

    public DateTime CheckIn
    {
        get => checkIn;
        set
        {
            checkIn = value.Date;
            if (checkOut <= checkIn)
                checkOut = checkIn.AddDays(1);
        }
    }

    public DateTime CheckOut
    {
        get => checkOut;
        set
        {
            var novoValor = value.Date;
            if (novoValor <= CheckIn)
                throw new ArgumentException("Check-out deve ser após o check-in.");
            checkOut = novoValor;
        }
    }

    public int Dias => Math.Max(1, (CheckOut - CheckIn).Days);

    public string Periodo => $"{CheckIn:dd/MM/yyyy} - {CheckOut:dd/MM/yyyy}";

    public decimal ValorTotal => CalcularValorTotal();

    public string ValorTotalFormatado => ValorTotal.ToString("C");

    public decimal CalcularValorTotal()
    {
        if (Suite is null)
            return 0m;

        var diaria = (Adultos * Suite.ValorDiariaAdulto) + (Criancas * Suite.ValorDiariaCrianca);
        return diaria * Dias;
    }
}
