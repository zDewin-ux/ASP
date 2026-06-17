using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace red_social.Models
{
    public class RedSocialContext : DbContext
    {
        public RedSocialContext() : base("DefaultConnection")
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Conexion> Conexiones { get; set; }
        public DbSet<PerfilEmpresa> PerfilesEmpresa { get; set; }
        public DbSet<Oferta> Ofertas { get; set; }
        public DbSet<Candidatura> Candidaturas { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedidos { get; set; }
        public DbSet<Factura> Facturas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.ManyToManyCascadeDeleteConvention>();

            modelBuilder.Entity<Rol>().ToTable("Roles");
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Publicacion>().ToTable("Publicaciones");
            modelBuilder.Entity<Comentario>().ToTable("Comentarios");
            modelBuilder.Entity<Conexion>().ToTable("Conexiones");
            modelBuilder.Entity<PerfilEmpresa>().ToTable("PerfilesEmpresa");
            modelBuilder.Entity<Oferta>().ToTable("Ofertas");
            modelBuilder.Entity<Candidatura>().ToTable("Candidaturas");
            modelBuilder.Entity<Pedido>().ToTable("Pedidos");
            modelBuilder.Entity<DetallePedido>().ToTable("DetallesPedidos");
            modelBuilder.Entity<Factura>().ToTable("Facturas");

            modelBuilder.Entity<Usuario>()
                .HasRequired(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Publicacion>()
                .HasRequired(p => p.Usuario)
                .WithMany(u => u.Publicaciones)
                .HasForeignKey(p => p.UsuarioId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Comentario>()
                .HasRequired(c => c.Usuario)
                .WithMany(u => u.Comentarios)
                .HasForeignKey(c => c.UsuarioId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Comentario>()
                .HasRequired(c => c.Publicacion)
                .WithMany(p => p.Comentarios)
                .HasForeignKey(c => c.PublicacionId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Conexion>()
                .HasRequired(c => c.UsuarioSeguidor)
                .WithMany(u => u.ConexionesSeguidor)
                .HasForeignKey(c => c.UsuarioIdSeguidor)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Conexion>()
                .HasRequired(c => c.UsuarioSeguido)
                .WithMany(u => u.ConexionesSeguido)
                .HasForeignKey(c => c.UsuarioIdSeguido)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PerfilEmpresa>()
                .HasRequired(p => p.Usuario)
                .WithOptional(u => u.PerfilEmpresa)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Oferta>()
                .HasRequired(o => o.PerfilEmpresa)
                .WithMany(p => p.Ofertas)
                .HasForeignKey(o => o.EmpresaId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Candidatura>()
                .HasRequired(c => c.Oferta)
                .WithMany(o => o.Candidaturas)
                .HasForeignKey(c => c.OfertaId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Candidatura>()
                .HasRequired(c => c.Usuario)
                .WithMany(u => u.Candidaturas)
                .HasForeignKey(c => c.UsuarioId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Pedido>()
                .HasRequired(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DetallePedido>()
                .HasRequired(d => d.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.PedidoId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Factura>()
                .HasRequired(f => f.Pedido)
                .WithMany(p => p.Facturas)
                .HasForeignKey(f => f.PedidoId)
                .WillCascadeOnDelete(false);
        }
    }
}