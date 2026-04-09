using System;
using System.Threading;
using System.Threading.Tasks;

namespace CapaPresentacion
{
    public class RecordatorioTimer : IDisposable
    {
        private readonly System.Threading.Timer _timer;
        private readonly int _intervalo;
        private readonly Func<Task> _callback;

        public RecordatorioTimer(Func<Task> callback, int intervalo = 30000)
        {
            _callback = callback ?? throw new ArgumentNullException(nameof(callback));
            _intervalo = intervalo;
            _timer = new System.Threading.Timer(TimerCallback, null, Timeout.Infinite, Timeout.Infinite);
        }

        public void Start()
        {
            _timer.Change(0, _intervalo);
        }

        public void Stop()
        {
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
        }

        private async void TimerCallback(object state)
        {
            try
            {
                await _callback();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en el temporizador de recordatorios: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
