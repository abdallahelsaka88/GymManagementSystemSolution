using GymManagemen.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagemen.DAL.Configrations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(U => U.Name)
                   .HasColumnType("nvarchar")
                   .HasMaxLength(50);

            builder.Property(U => U.Email)
                   .HasColumnType("nvarchar")
                   .HasMaxLength(100);

            builder.Property(U => U.Phone)
                   .HasColumnType("nvarchar")
                   .HasMaxLength(11);

            builder.HasIndex(U=>U.Phone).IsUnique();
            builder.HasIndex(U=>U.Email).IsUnique();


            builder.OwnsOne(U => U.Address, address =>
            {
                address.Property(a => a.Street)
                       .HasColumnType("varchar")
                       .HasColumnName("Street")
                       .HasMaxLength(30);

                address.Property(a => a.City)
                       .HasColumnType("varchar")
                       .HasColumnName("City")
                       .HasMaxLength(30);


                address.Property(a => a.BuildingNumber)
                       .HasColumnName("BuildingNumber");

            });

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("EmailCheck", "Email Like '_%@_%._%'");
                tb.HasCheckConstraint("PhoneCheck", "Phone Like '010%' or Phone Like '011%' or Phone Like '012%' or Phone Like '015%'");
            });

        }
    }
}
