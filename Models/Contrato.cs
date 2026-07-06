namespace ContratosEnergia.Models;

public class Contrato
{
    public int Id { get; set; }
    public string NombreCliente { get; set; }
    public string TipoCliente { get; set; }
    public decimal PotenciaKW { get; set; }
    public DateTime FechaInicio { get; set; }
}