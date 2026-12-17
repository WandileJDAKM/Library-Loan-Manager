namespace Library_Loan_Manager.Services
{
    public class AuditLogger : IDisposable
    {
        private StreamWriter? _writer = new StreamWriter("audit.log", append: true);// holds a file handle

        private bool _disposed;

        public void Log(string message)
        {
            ObjectDisposedException.ThrowIf(_disposed, this); // can't use after dispose
            _writer.WriteLine($"{DateTime.Now: yyyy-MM-dd HH:mm:ss}| {message}");
            _writer.Flush();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this); // cleanup done, so the GC can skip the finaliser
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;           // safe to call twice
            if (disposing)                   // true = called by us; free managed resources
            {
                _writer?.Dispose();
                _writer = null;
            }
            _disposed = true;
        }

        ~AuditLogger() => Dispose(false);    // finaliser: safety net if nobody called Dispose
    }

}

