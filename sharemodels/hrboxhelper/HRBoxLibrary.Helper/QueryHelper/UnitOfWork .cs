using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace HRBoxLibrary.Helper.QueryHelper
{
    public interface IUnitOfWork : IDisposable
    {
        Guid Id { get; }
        SqlConnection Connection { get; }
        IDbTransaction Transaction { get; }
        StringBuilder InfoMessageBuilder { get; }
        void Begin();
        void Commit();
        void Rollback();
    }

    public sealed class DalSession : IDisposable
    {
        private readonly SqlConnection _connection;
        private readonly UnitOfWork _unitOfWork;

        public string Message { get; set; }

        public DalSession(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
            _connection.Open();
            _unitOfWork = new UnitOfWork(_connection);
        }

        public UnitOfWork UnitOfWork => _unitOfWork;

        public void Dispose()
        {
            _unitOfWork?.Dispose();
            _connection?.Dispose();
        }
    }

    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly SqlConnection _connection;
        private IDbTransaction _transaction;
        private readonly Guid _id;
        private readonly StringBuilder _infoMessageBuilder;

        public UnitOfWork(SqlConnection connection)
        {
            _id = Guid.NewGuid();
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _infoMessageBuilder = new StringBuilder();
            _connection.InfoMessage += OnInfoMessageEvent;
        }

        public SqlConnection Connection => _connection;
        public IDbTransaction Transaction => _transaction;
        public Guid Id => _id;
        public StringBuilder InfoMessageBuilder => _infoMessageBuilder;

        public void Begin()
        {
            if (_transaction != null)
                throw new InvalidOperationException("Transaction already started.");
            _transaction = _connection.BeginTransaction();
        }

        public void Commit()
        {
            if (_transaction == null)
                throw new InvalidOperationException("No transaction started.");

            _transaction.Commit();
            _transaction.Dispose();
            _transaction = null;
        }

        public void Rollback()
        {
            if (_transaction == null)
                throw new InvalidOperationException("No transaction started.");

            _transaction.Rollback();
            _transaction.Dispose();
            _transaction = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection.InfoMessage -= OnInfoMessageEvent;
            // ⚠ do NOT dispose connection here, DalSession controls the connection lifecycle
        }

        private void OnInfoMessageEvent(object _, SqlInfoMessageEventArgs args)
        {
            if (_infoMessageBuilder.Length > 0)
            {
                _infoMessageBuilder.AppendLine();
            }
            _infoMessageBuilder.Append(args.Message);
        }
    }
}
