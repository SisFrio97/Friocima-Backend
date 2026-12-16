using Friocima_API.Models;
using Npgsql;

namespace Friocima_API.Services
{
    public class AsistenciaService
    {
        private readonly string _connectionString;

        public AsistenciaService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("BioTime") ?? throw new InvalidOperationException("No se encontró la cadena de conexión BioTime.");
        }

        public async Task<List<AsistenciaModel>> ObtenerAsistencia(
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            var resultado = new List<AsistenciaModel>();

            const string sql = @"
                SELECT
                    pe.id AS id_empleado,
                    CONCAT(pe.first_name, ' ', pe.last_name) AS empleado,
                    CASE
                        WHEN pe.gender = 'M' THEN 'MASCULINO'
                        WHEN pe.gender = 'F' THEN 'FEMENINO'
                        ELSE 'OTRA'
                    END AS genero,
                    pd.id AS id_departamento,
                    pd.dept_name AS departamento,
                    it.punch_time::DATE AS fecha,
                    MIN(it.punch_time::TIME) AS primera_checada,
                    MAX(it.punch_time::TIME) AS ultima_checada
                FROM personnel_employee AS pe
                INNER JOIN personnel_department AS pd
                    ON pe.department_id = pd.id
                INNER JOIN iclock_transaction AS it
                    ON it.emp_id = pe.id
                WHERE
                    it.punch_time >= @FechaInicio
                    AND it.punch_time < (@FechaFin + INTERVAL '1 day')
                GROUP BY
                    pe.id,
                    pe.first_name,
                    pe.last_name,
                    pe.gender,
                    pd.id,
                    pd.dept_name,
                    it.punch_time::DATE
                ORDER BY empleado, fecha;";

            await using var conexion = new NpgsqlConnection(_connectionString);
            await conexion.OpenAsync();

            await using var comando = new NpgsqlCommand(sql, conexion);

            comando.Parameters.AddWithValue("FechaInicio", fechaInicio.Date);
            comando.Parameters.AddWithValue("FechaFin", fechaFin.Date);

            await using var reader = await comando.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                resultado.Add(new AsistenciaModel
                {
                    IdEmpleado = reader.GetInt32(0),
                    Empleado = reader.GetString(1),
                    Genero = reader.GetString(2),
                    IdDepartamento = reader.GetInt32(3),
                    Departamento = reader.GetString(4),
                    Fecha = reader.GetDateTime(5),
                    PrimeraChecada = reader.GetTimeSpan(6),
                    UltimaChecada = reader.GetTimeSpan(7)
                });
            }

            return resultado;
        }


    }
}
