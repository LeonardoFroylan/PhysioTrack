using PhysioTrack.Models;
using PhysioTrack.Services;
using Plugin.LocalNotification;

namespace PhysioTrack
{
    public partial class MainPage : ContentPage
    {
        // Servicio de Supabase para operaciones CRUD
        private readonly SupabaseService _supabaseService;
        private Paciente? _pacienteSeleccionado = null;

        // Lista auxiliar para el buscador (guarda todos para no recargar de internet al buscar)
        private List<Paciente> _todosLosPacientes = new List<Paciente>();

        public MainPage(SupabaseService service)
        {
            //Arranque de la pagina y servicio
            
            InitializeComponent();
            _supabaseService = service;
            CitaDatePicker.MinimumDate = DateTime.Now;
        }

        protected override async void OnAppearing()
        {
            //Carga de datos al aparecer la pagina
            base.OnAppearing();
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            if (LoadingSpinner != null) LoadingSpinner.IsRunning = true;
            try
            {
                await _supabaseService.InitializeAsync();
                var lista = await _supabaseService.GetPacientesAsync();

                // Guardamos copia en memoria para el buscador
                _todosLosPacientes = lista.OrderBy(p => p.EstaDadoAlta).ToList();

                // Mostramos la lista completa al inicio
                if (PacientesList != null) PacientesList.ItemsSource = _todosLosPacientes;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                if (LoadingSpinner != null) LoadingSpinner.IsRunning = false;
            }
        }

        // --- 1. BUSCADOR ---
        private void OnBuscadorTextChanged(object sender, TextChangedEventArgs e)
        {
            var texto = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(texto))
            {
                PacientesList.ItemsSource = _todosLosPacientes; // Mostrar todos
            }
            else
            {
                // Filtrar por nombre
                var filtrados = _todosLosPacientes
                    .Where(p => p.NombreCompleto != null && p.NombreCompleto.ToLower().Contains(texto))
                    .ToList();
                PacientesList.ItemsSource = filtrados;
            }
        }

        // --- 2. SELECCIÓN Y EDICIÓN ---
        private void OnPacienteTapped(object sender, TappedEventArgs e)
        {
            var paciente = e.Parameter as Paciente;
            if (paciente == null) return;

            _pacienteSeleccionado = paciente;

            NombreEntry.Text = paciente.NombreCompleto ?? "";
            DiagnosticoEntry.Text = paciente.Diagnostico ?? "";
            TelefonoEntry.Text = paciente.Telefono ?? "";
            TratamientoEntry.Text = paciente.TratamientoActual ?? "";

            // IMPORTANTE: Primero seteamos el checkbox, esto disparará el evento OnAltaCheckedChanged
            AltaCheckBox.IsChecked = paciente.EstaDadoAlta;

            // Manejo especial visual para ALTA
            if (paciente.EstaDadoAlta && paciente.FechaAlta != null)
            {
                LblMensajeAlta.Text = $"⚠️ DADO DE ALTA DESDE: {paciente.FechaAlta.Value:dd/MM/yyyy}";
                LblMensajeAlta.IsVisible = true;
                SectionCita.IsVisible = false; // Ocultamos selector de fecha
            }
            else
            {
                // Si no está dado de alta, mostramos la próxima cita
                LblMensajeAlta.IsVisible = false;
                SectionCita.IsVisible = true;

                if (paciente.ProximaCita != null)
                {
                    CitaDatePicker.Date = paciente.ProximaCita.Value.Date;
                    CitaTimePicker.Time = paciente.ProximaCita.Value.TimeOfDay;
                }
                else
                {
                    CitaDatePicker.Date = DateTime.Now;
                }
            }

            //botones de guardar y eliminar cambio de animacion y visibilidad
            BtnGuardar.Text = "Actualizar Paciente";
            BtnGuardar.BackgroundColor = Colors.Orange;
            BtnEliminar.IsVisible = true; // Mostrar botón borrar
        }

        // --- 3. LÓGICA VISUAL AL MARCAR/DESMARCAR ALTA ---
        private void OnAltaCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            bool estaDadoAlta = e.Value;

            if (estaDadoAlta)
            {
                // Si marcamos Alta, ocultamos la fecha de cita
                SectionCita.IsVisible = false;
                LblMensajeAlta.IsVisible = true;

                // Si ya tenía fecha guardada, la mostramos, si no, mostramos "Hoy"
                if (_pacienteSeleccionado != null && _pacienteSeleccionado.FechaAlta != null)
                    LblMensajeAlta.Text = $"⚠️ SE DARÁ DE ALTA (Fecha: {_pacienteSeleccionado.FechaAlta:dd/MM/yyyy})";
                else
                    LblMensajeAlta.Text = $"⚠️ SE DARÁ DE ALTA HOY ({DateTime.Now:dd/MM/yyyy})";
            }
            else
            {
                // REINGRESO: Si desmarcamos, vuelve a pedir fecha de cita
                SectionCita.IsVisible = true;
                LblMensajeAlta.IsVisible = false;
            }
        }

        // --- 4. LIMPIAR ---
        private void OnLimpiarClicked(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        //borrar los datos del formulario y deja en blanco
        private void LimpiarFormulario()
        {
            _pacienteSeleccionado = null;
            NombreEntry.Text = "";
            DiagnosticoEntry.Text = "";
            TelefonoEntry.Text = "";
            TratamientoEntry.Text = "";
            AltaCheckBox.IsChecked = false; // Esto resetea la visibilidad por el evento

            CitaDatePicker.Date = DateTime.Now;
            PacientesList.SelectedItem = null;
            BtnGuardar.Text = "Guardar Nuevo";
            BtnGuardar.BackgroundColor = Color.FromArgb("#00695C"); // Volver a verde
            BtnEliminar.IsVisible = false; // Ocultar borrar
            BuscadorPacientes.Text = ""; // Limpiar busqueda
        }

        // --- 5. ELIMINAR ---
        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (_pacienteSeleccionado == null) return;

            //mensaje de verificacion de accion de eliminar
            bool confirmar = await DisplayAlert("Eliminar",
                $"¿Seguro que deseas eliminar a {_pacienteSeleccionado.NombreCompleto}?\nEsta acción no se puede deshacer.",
                "Sí, Eliminar", "Cancelar");

            //Confirmacion para eliminar
            if (confirmar)
            {
                if (LoadingSpinner != null) LoadingSpinner.IsRunning = true;
                try
                {
                    await _supabaseService.DeletePacienteAsync(_pacienteSeleccionado);
                    await DisplayAlert("Eliminado", "Paciente eliminado correctamente.", "OK");
                    LimpiarFormulario();
                    await CargarDatos();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", ex.Message, "OK");
                }
                finally
                {
                    if (LoadingSpinner != null) LoadingSpinner.IsRunning = false;
                }
            }
        }

        // --- 6. GUARDAR ---
        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text)) return;

            if (LoadingSpinner != null) LoadingSpinner.IsRunning = true;

            DateTime fechaHoraCita = CitaDatePicker.Date + CitaTimePicker.Time;
            bool esAlta = AltaCheckBox.IsChecked;

            try
            {
                if (_pacienteSeleccionado == null)
                {
                    
                    var nuevo = new Paciente
                    {
                        NombreCompleto = NombreEntry.Text,
                        Diagnostico = DiagnosticoEntry.Text,
                        Telefono = TelefonoEntry.Text,
                        TratamientoActual = TratamientoEntry.Text,
                        EstaDadoAlta = esAlta,
                        // Si es Alta desde el inicio, guardamos la fecha de hoy, si no, fecha nula
                        FechaAlta = esAlta ? DateTime.Now : null,
                        // Si es Alta, cita nula. Si no, la fecha seleccionada
                        ProximaCita = esAlta ? null : fechaHoraCita
                    };
                    await _supabaseService.AddPacienteAsync(nuevo);
                    if (!esAlta) await ProgramarNotificacion(nuevo);
                }
                else
                {
                    // ACTUALIZAR
                    _pacienteSeleccionado.NombreCompleto = NombreEntry.Text;
                    _pacienteSeleccionado.Diagnostico = DiagnosticoEntry.Text;
                    _pacienteSeleccionado.Telefono = TelefonoEntry.Text;
                    _pacienteSeleccionado.TratamientoActual = TratamientoEntry.Text;

                    // Lógica de Reingreso / Alta
                    if (esAlta && !_pacienteSeleccionado.EstaDadoAlta)
                    {
                        // Se está dando de alta AHORA
                        _pacienteSeleccionado.FechaAlta = DateTime.Now;
                        _pacienteSeleccionado.ProximaCita = null; // Borramos cita pendiente
                    }
                    else if (!esAlta && _pacienteSeleccionado.EstaDadoAlta)
                    {
                        // REINGRESO: Estaba de alta y ahora vuelve
                        _pacienteSeleccionado.FechaAlta = null; // Borramos fecha de alta (o podrías dejarla como historial)
                        _pacienteSeleccionado.ProximaCita = fechaHoraCita; // Nueva cita
                    }
                    else if (!esAlta)
                    {
                        // Actualización normal (cambio de cita)
                        _pacienteSeleccionado.ProximaCita = fechaHoraCita;
                    }

                    _pacienteSeleccionado.EstaDadoAlta = esAlta;

                    await _supabaseService.UpdatePacienteAsync(_pacienteSeleccionado);
                    if (!esAlta) await ProgramarNotificacion(_pacienteSeleccionado);
                }

                await DisplayAlert("Éxito", "Datos guardados.", "OK");
                LimpiarFormulario();
                await CargarDatos();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                if (LoadingSpinner != null) LoadingSpinner.IsRunning = false;
            }
        }

        //PROGRAMACION DE LAS Notificaciones
        private async Task ProgramarNotificacion(Paciente p)
        {
            if (p.EstaDadoAlta || p.ProximaCita == null || p.ProximaCita < DateTime.Now) return;

            var request = new NotificationRequest
            {
                NotificationId = p.Id,
                Title = "Cita Próxima",
                Description = $"{p.NombreCompleto} - {p.ProximaCita.Value:hh:mm tt}",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = p.ProximaCita.Value.AddHours(-1),
                    RepeatType = NotificationRepeat.No
                }
            };
            await LocalNotificationCenter.Current.Show(request);
        }
    }
}

