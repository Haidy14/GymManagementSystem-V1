using GymManagementSystemOnline.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystemOnline.Configurations
{
    public class MemberShipConfigurations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasOne(Ms => Ms.Plan)
           .WithMany(P => P.PlanSubscriptions)
           .HasForeignKey(Ms => Ms.PlanId)
           .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(Ms => Ms.Member)
          .WithMany(P => P.MemberSubscriptions)
          .HasForeignKey(Ms => Ms.MemberId)
          .OnDelete(DeleteBehavior.Restrict);


            builder.Ignore(X => X.Status);
        }
    }
}
