using Microsoft.EntityFrameworkCore;

namespace Shared.Data
{
    public class SupermercadoContext : DbContext
    {
        public SupermercadoContext(DbContextOptions<SupermercadoContext> options) : base(options)
        {
        }
    }
}