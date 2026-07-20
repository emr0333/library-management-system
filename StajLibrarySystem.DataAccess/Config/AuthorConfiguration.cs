using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StajLibrarySystem.Core;


namespace StajLibrarySystem.DataAccess.Configurations
{
    public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {

            builder.HasKey(author => author.Id);

            builder.Property(author => author.FirstName)
                .IsRequired()
                .HasMaxLength(30).IsUnicode(true);


            builder.Property(author => author.LastName)
                .IsRequired()
                .HasMaxLength(30).IsUnicode(true);


        }

    }
}









