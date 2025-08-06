namespace DapperSalesProject9.wwwroot.DAL.Context
{
    public class DapperSalesContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DapperSalesContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("connection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
