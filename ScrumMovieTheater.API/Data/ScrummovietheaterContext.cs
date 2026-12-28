using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microting.EntityFrameworkCore.MySql.Scaffolding.Internal;
using ScrumMovieTheater.API.DbModels;

namespace ScrumMovieTheater.API.Data;

public partial class ScrummovietheaterContext : DbContext
{
    public ScrummovietheaterContext()
    {
    }

    public ScrummovietheaterContext(DbContextOptions<ScrummovietheaterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auditorium> Auditoriums { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Concessioninventory> Concessioninventories { get; set; }

    public virtual DbSet<Concessionitem> Concessionitems { get; set; }

    public virtual DbSet<Efmigrationshistory> Efmigrationshistories { get; set; }

    public virtual DbSet<Inventorytransaction> Inventorytransactions { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Orderitem> Orderitems { get; set; }

    public virtual DbSet<Showtime> Showtimes { get; set; }

    public virtual DbSet<Theater> Theaters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseMySql("name=ConnectionStrings:ScrumMovieTheater", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.46-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Auditorium>(entity =>
        {
            entity.HasKey(e => e.AuditoriumId).HasName("PRIMARY");

            entity.ToTable("auditorium");

            entity.HasIndex(e => e.TheaterId, "IX_auditorium_TheaterId");

            entity.HasOne(d => d.Theater).WithMany(p => p.Auditoria).HasForeignKey(d => d.TheaterId);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("bookings");

            entity.HasIndex(e => e.ShowtimeId, "IX_bookings_ShowtimeId");

            entity.Property(e => e.BookedAt).HasMaxLength(6);

            entity.HasOne(d => d.Showtime).WithMany(p => p.Bookings).HasForeignKey(d => d.ShowtimeId);
        });

        modelBuilder.Entity<Concessioninventory>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PRIMARY");

            entity.ToTable("concessioninventory");

            entity.HasIndex(e => e.ConcessionItemId, "IX_concessioninventory_ConcessionItemId");

            entity.HasIndex(e => e.TheaterId, "IX_concessioninventory_TheaterId");

            entity.HasOne(d => d.ConcessionItem).WithMany(p => p.Concessioninventories).HasForeignKey(d => d.ConcessionItemId);

            entity.HasOne(d => d.Theater).WithMany(p => p.Concessioninventories).HasForeignKey(d => d.TheaterId);
        });

        modelBuilder.Entity<Concessionitem>(entity =>
        {
            entity.HasKey(e => e.ConcessionItemId).HasName("PRIMARY");

            entity.ToTable("concessionitems");
        });

        modelBuilder.Entity<Efmigrationshistory>(entity =>
        {
            entity.HasKey(e => e.MigrationId).HasName("PRIMARY");

            entity.ToTable("__efmigrationshistory");

            entity.Property(e => e.MigrationId).HasMaxLength(150);
            entity.Property(e => e.ProductVersion).HasMaxLength(32);
        });

        modelBuilder.Entity<Inventorytransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PRIMARY");

            entity.ToTable("inventorytransactions");

            entity.HasIndex(e => e.InventoryId, "IX_inventorytransactions_InventoryId");

            entity.Property(e => e.Date).HasMaxLength(6);

            entity.HasOne(d => d.Inventory).WithMany(p => p.Inventorytransactions).HasForeignKey(d => d.InventoryId);
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.MovieId).HasName("PRIMARY");

            entity.ToTable("movie");

            entity.Property(e => e.ReleaseDate).HasMaxLength(6);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.BookingId, "IX_orders_BookingId");

            entity.Property(e => e.OrderDate).HasMaxLength(6);

            entity.HasOne(d => d.Booking).WithMany(p => p.Orders).HasForeignKey(d => d.BookingId);
        });

        modelBuilder.Entity<Orderitem>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PRIMARY");

            entity.ToTable("orderitems");

            entity.HasIndex(e => e.ConcessionItemId, "IX_orderitems_ConcessionItemId");

            entity.HasIndex(e => e.OrderId, "IX_orderitems_OrderId");

            entity.HasOne(d => d.ConcessionItem).WithMany(p => p.Orderitems).HasForeignKey(d => d.ConcessionItemId);

            entity.HasOne(d => d.Order).WithMany(p => p.Orderitems).HasForeignKey(d => d.OrderId);
        });

        modelBuilder.Entity<Showtime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("showtimes");

            entity.HasIndex(e => e.AuditoriumId, "IX_showtimes_AuditoriumId");

            entity.HasIndex(e => e.MovieId, "IX_showtimes_MovieId");

            entity.HasIndex(e => e.TheaterId, "IX_showtimes_TheaterId");

            entity.Property(e => e.ShowDate).HasMaxLength(6);
            entity.Property(e => e.TimeSlot).HasMaxLength(6);

            entity.HasOne(d => d.Auditorium).WithMany(p => p.Showtimes).HasForeignKey(d => d.AuditoriumId);

            entity.HasOne(d => d.Movie).WithMany(p => p.Showtimes).HasForeignKey(d => d.MovieId);

            entity.HasOne(d => d.Theater).WithMany(p => p.Showtimes).HasForeignKey(d => d.TheaterId);
        });

        modelBuilder.Entity<Theater>(entity =>
        {
            entity.HasKey(e => e.TheaterId).HasName("PRIMARY");

            entity.ToTable("theater");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
