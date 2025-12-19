using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PhysioTrack.Models;

namespace PhysioTrack.Services
{
    public class SupabaseService
    {
        //conexion a la base de datos supabase URL y KEY
        private const string SupabaseUrl = "https://kusmgpkavfpluzgnypfm.supabase.co";
        private const string SupabaseKey = "sb_publishable_Eez3wkRFBS50YQv0Ap3xyA_gpfkTz_b";

        private readonly Supabase.Client _client;

        // Constructor para inicializar el cliente de Supabase
        public SupabaseService()
        {
            var options = new Supabase.SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true
            };
            // Inicializar el cliente de Supabase con la URL, clave y opciones
            _client = new Supabase.Client(SupabaseUrl, SupabaseKey, options);
        }

        public async Task InitializeAsync()
        {
            await _client.InitializeAsync();
        }
        // Obtener la lista de pacientes desde la base de datos
        public async Task<List<Paciente>> GetPacientesAsync()
        {
            var result = await _client.From<Paciente>().Get();
            return result.Models;
        }

        // Guardar un nuevo paciente
        public async Task AddPacienteAsync(Paciente paciente)
        {
            await _client.From<Paciente>().Insert(paciente);
        }

        // Borrar paciente (Opcional)
        public async Task DeletePacienteAsync(Paciente paciente)
        {
            await _client.From<Paciente>().Delete(paciente);
        }

        public async Task UpdatePacienteAsync(Paciente paciente)
        {
            await _client.From<Paciente>().Update(paciente);
        }
    }
}
