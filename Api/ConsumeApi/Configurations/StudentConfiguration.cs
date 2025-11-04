using ConsumeApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsumeApi.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(c => c.FullName)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(c => c.Age)
                .IsRequired();
        }
    }
}