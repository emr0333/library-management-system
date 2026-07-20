using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Config
{
   public sealed class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(member => member.Id);

            builder.Property(member => member.FirstName)
                .IsRequired()
                .HasMaxLength(30)
                .IsUnicode();

            builder.Property(member => member.LastName)
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode();

            builder.Property(member => member.Email)
                .IsRequired()
                .HasMaxLength(254)
                .IsUnicode(false);

            builder.Property(member => member.PhoneNumber)
                .IsRequired()
                .HasMaxLength(20)
                .IsUnicode(false);


        }


    }
}
