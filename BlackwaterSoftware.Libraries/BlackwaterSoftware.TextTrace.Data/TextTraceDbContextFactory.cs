using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace BlackwaterSoftware.TextTrace.Data
{
    public sealed class TextTraceDbContextFactory : IDesignTimeDbContextFactory<TextTraceDbContext>
    {
        public TextTraceDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<TextTraceDbContext>();
            options.UseSqlite("Data Source=texttrace.db");
            return new TextTraceDbContext(options.Options);
        }
    }
}
