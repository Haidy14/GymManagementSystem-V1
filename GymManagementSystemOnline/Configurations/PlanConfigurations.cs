using GymManagementSystemOnline.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemOnline.Configurations
{
    public class PlanConfigurations
    {
        public class SessionConfiguration : IEntityTypeConfiguration<Plan>
        {
            public void Configure(EntityTypeBuilder<Plan> builder)
            {
                builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

                builder.ToTable(T =>
                {
                    T.HasCheckConstraint(
                        "DurationDays_Check",
                        "DurationDays Between 1 AND 365");
                });

            }
        }
    }
}
