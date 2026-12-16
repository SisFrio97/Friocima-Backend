namespace Friocima_API.Models
{
    public class AsistenciaModel
    {
        public int IdEmpleado { get; set; }
        public string Empleado { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public int IdDepartamento { get; set; }
        public string Departamento { get; set; } = string.Empty;
        public DateTime Fecha {  get; set; }
        public TimeSpan PrimeraChecada { get; set; }
        public TimeSpan UltimaChecada { get; set; }
    }
}
