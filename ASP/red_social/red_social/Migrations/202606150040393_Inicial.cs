namespace red_social.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Candidaturas",
                c => new
                    {
                        CandidaturaId = c.Int(nullable: false, identity: true),
                        OfertaId = c.Int(nullable: false),
                        UsuarioId = c.Int(nullable: false),
                        FechaPostulacion = c.DateTime(nullable: false),
                        Estado = c.String(maxLength: 50),
                        Observaciones = c.String(maxLength: 1000),
                    })
                .PrimaryKey(t => t.CandidaturaId)
                .ForeignKey("dbo.Ofertas", t => t.OfertaId, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioId, cascadeDelete: true)
                .Index(t => t.OfertaId)
                .Index(t => t.UsuarioId);
            
            CreateTable(
                "dbo.Ofertas",
                c => new
                    {
                        OfertaId = c.Int(nullable: false, identity: true),
                        EmpresaId = c.Int(nullable: false),
                        Titulo = c.String(nullable: false, maxLength: 255),
                        Descripcion = c.String(nullable: false),
                        Ubicacion = c.String(maxLength: 255),
                        TipoContrato = c.String(maxLength: 50),
                        SalarioMinimo = c.Decimal(precision: 18, scale: 2),
                        SalarioMaximo = c.Decimal(precision: 18, scale: 2),
                        FechaPublicacion = c.DateTime(nullable: false),
                        FechaVencimiento = c.DateTime(),
                        Estado = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.OfertaId)
                .ForeignKey("dbo.PerfilEmpresas", t => t.EmpresaId, cascadeDelete: true)
                .Index(t => t.EmpresaId);
            
            CreateTable(
                "dbo.PerfilEmpresas",
                c => new
                    {
                        EmpresaId = c.Int(nullable: false),
                        NombreEmpresa = c.String(nullable: false, maxLength: 255),
                        SitioWeb = c.String(),
                        Industria = c.String(maxLength: 100),
                        TamanoEmpresa = c.String(maxLength: 50),
                        Logo = c.String(),
                        Descripcion = c.String(maxLength: 2000),
                        FechaCreacion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EmpresaId)
                .ForeignKey("dbo.Usuarios", t => t.EmpresaId)
                .Index(t => t.EmpresaId);
            
            CreateTable(
                "dbo.Usuarios",
                c => new
                    {
                        UsuarioId = c.Int(nullable: false, identity: true),
                        Email = c.String(nullable: false, maxLength: 255),
                        NombreUsuario = c.String(nullable: false, maxLength: 100),
                        PasswordHash = c.String(nullable: false),
                        Nombres = c.String(maxLength: 100),
                        Apellidos = c.String(maxLength: 100),
                        FotoPerfil = c.String(),
                        Biografia = c.String(maxLength: 500),
                        Telefono = c.String(maxLength: 20),
                        RolId = c.Int(nullable: false),
                        Activo = c.Boolean(nullable: false),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaActualizacion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.UsuarioId)
                .ForeignKey("dbo.Roles", t => t.RolId)
                .Index(t => t.RolId);
            
            CreateTable(
                "dbo.Comentarios",
                c => new
                    {
                        ComentarioId = c.Int(nullable: false, identity: true),
                        PublicacionId = c.Int(nullable: false),
                        UsuarioId = c.Int(nullable: false),
                        Contenido = c.String(nullable: false, maxLength: 2000),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaActualizacion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ComentarioId)
                .ForeignKey("dbo.Publicacions", t => t.PublicacionId, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioId, cascadeDelete: true)
                .Index(t => t.PublicacionId)
                .Index(t => t.UsuarioId);
            
            CreateTable(
                "dbo.Publicacions",
                c => new
                    {
                        PublicacionId = c.Int(nullable: false, identity: true),
                        UsuarioId = c.Int(nullable: false),
                        Contenido = c.String(nullable: false),
                        Imagen = c.String(),
                        FechaCreacion = c.DateTime(nullable: false),
                        FechaActualizacion = c.DateTime(nullable: false),
                        Estado = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.PublicacionId)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioId, cascadeDelete: true)
                .Index(t => t.UsuarioId);
            
            CreateTable(
                "dbo.Conexions",
                c => new
                    {
                        ConexionId = c.Int(nullable: false, identity: true),
                        UsuarioIdSeguidor = c.Int(nullable: false),
                        UsuarioIdSeguido = c.Int(nullable: false),
                        FechaConexion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ConexionId)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioIdSeguido, cascadeDelete: true)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioIdSeguidor)
                .Index(t => t.UsuarioIdSeguidor)
                .Index(t => t.UsuarioIdSeguido);
            
            CreateTable(
                "dbo.Pedidoes",
                c => new
                    {
                        PedidoId = c.Int(nullable: false, identity: true),
                        UsuarioId = c.Int(nullable: false),
                        FechaPedido = c.DateTime(nullable: false),
                        FechaEntrega = c.DateTime(),
                        Estado = c.String(maxLength: 50),
                        Total = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Observaciones = c.String(maxLength: 1000),
                    })
                .PrimaryKey(t => t.PedidoId)
                .ForeignKey("dbo.Usuarios", t => t.UsuarioId, cascadeDelete: true)
                .Index(t => t.UsuarioId);
            
            CreateTable(
                "dbo.DetallePedidoes",
                c => new
                    {
                        DetallePedidoId = c.Int(nullable: false, identity: true),
                        PedidoId = c.Int(nullable: false),
                        NombreProducto = c.String(nullable: false, maxLength: 255),
                        Cantidad = c.Int(nullable: false),
                        PrecioUnitario = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Subtotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.DetallePedidoId)
                .ForeignKey("dbo.Pedidoes", t => t.PedidoId, cascadeDelete: true)
                .Index(t => t.PedidoId);
            
            CreateTable(
                "dbo.Facturas",
                c => new
                    {
                        FacturaId = c.Int(nullable: false, identity: true),
                        PedidoId = c.Int(nullable: false),
                        NumeroFactura = c.String(nullable: false, maxLength: 50),
                        FechaEmision = c.DateTime(nullable: false),
                        FechaVencimiento = c.DateTime(),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Estado = c.String(maxLength: 50),
                        Observaciones = c.String(maxLength: 1000),
                    })
                .PrimaryKey(t => t.FacturaId)
                .ForeignKey("dbo.Pedidoes", t => t.PedidoId, cascadeDelete: true)
                .Index(t => t.PedidoId);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        RolId = c.Int(nullable: false, identity: true),
                        NombreRol = c.String(),
                        Descripcion = c.String(),
                        FechaCreacion = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.RolId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Candidaturas", "UsuarioId", "dbo.Usuarios");
            DropForeignKey("dbo.Candidaturas", "OfertaId", "dbo.Ofertas");
            DropForeignKey("dbo.Ofertas", "EmpresaId", "dbo.PerfilEmpresas");
            DropForeignKey("dbo.PerfilEmpresas", "EmpresaId", "dbo.Usuarios");
            DropForeignKey("dbo.Usuarios", "RolId", "dbo.Roles");
            DropForeignKey("dbo.Pedidoes", "UsuarioId", "dbo.Usuarios");
            DropForeignKey("dbo.Facturas", "PedidoId", "dbo.Pedidoes");
            DropForeignKey("dbo.DetallePedidoes", "PedidoId", "dbo.Pedidoes");
            DropForeignKey("dbo.Conexions", "UsuarioIdSeguidor", "dbo.Usuarios");
            DropForeignKey("dbo.Conexions", "UsuarioIdSeguido", "dbo.Usuarios");
            DropForeignKey("dbo.Comentarios", "UsuarioId", "dbo.Usuarios");
            DropForeignKey("dbo.Comentarios", "PublicacionId", "dbo.Publicacions");
            DropForeignKey("dbo.Publicacions", "UsuarioId", "dbo.Usuarios");
            DropIndex("dbo.Facturas", new[] { "PedidoId" });
            DropIndex("dbo.DetallePedidoes", new[] { "PedidoId" });
            DropIndex("dbo.Pedidoes", new[] { "UsuarioId" });
            DropIndex("dbo.Conexions", new[] { "UsuarioIdSeguido" });
            DropIndex("dbo.Conexions", new[] { "UsuarioIdSeguidor" });
            DropIndex("dbo.Publicacions", new[] { "UsuarioId" });
            DropIndex("dbo.Comentarios", new[] { "UsuarioId" });
            DropIndex("dbo.Comentarios", new[] { "PublicacionId" });
            DropIndex("dbo.Usuarios", new[] { "RolId" });
            DropIndex("dbo.PerfilEmpresas", new[] { "EmpresaId" });
            DropIndex("dbo.Ofertas", new[] { "EmpresaId" });
            DropIndex("dbo.Candidaturas", new[] { "UsuarioId" });
            DropIndex("dbo.Candidaturas", new[] { "OfertaId" });
            DropTable("dbo.Roles");
            DropTable("dbo.Facturas");
            DropTable("dbo.DetallePedidoes");
            DropTable("dbo.Pedidoes");
            DropTable("dbo.Conexions");
            DropTable("dbo.Publicacions");
            DropTable("dbo.Comentarios");
            DropTable("dbo.Usuarios");
            DropTable("dbo.PerfilEmpresas");
            DropTable("dbo.Ofertas");
            DropTable("dbo.Candidaturas");
        }
    }
}
