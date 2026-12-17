using GymManagementSystemOnline.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemOnline.Configurations
{
        public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
        {
            public void Configure(EntityTypeBuilder<T> builder)
            {
                builder.Property(x => x.Name)
                    .HasColumnType("varchar")
                    .HasMaxLength(50);

                builder.Property(x => x.Phone)
                    .HasColumnType("varchar")
                    .HasMaxLength(11);

                builder.HasIndex(x => x.Email).IsUnique();

                builder.HasIndex(x => x.Phone).IsUnique();

                builder.ComplexProperty(x => x.Address);

                builder.ToTable(t =>
                {
                t.HasCheckConstraint(
                    "Email_FormatCheck",
                    "Email like '_%@_%._%'");

                    t.HasCheckConstraint("Phone_FormatCheck","Len(Phone)=11 And (Phone like '010%' Or Phone like '011%' Or Phone like '015%' Or Phone like '012%')" );
                });
        }
        }
    
}
