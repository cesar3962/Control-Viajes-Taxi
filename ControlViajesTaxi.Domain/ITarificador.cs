namespace ControlViajesTaxi.Domain
{
    public interface ITarificador
    {
        decimal Calcular(Viaje viaje);
    }
}