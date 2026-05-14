namespace AracKiralamaOtomasyonu.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ilkKurulum : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Araclars",
                c => new
                    {
                        AracID = c.Int(nullable: false, identity: true),
                        Marka = c.String(),
                        Model = c.String(),
                        Plaka = c.String(),
                        Yil = c.Int(nullable: false),
                        Renk = c.String(),
                        VitesTipi = c.String(),
                        YakitTipi = c.String(),
                        GunlukUcret = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Durum = c.String(),
                    })
                .PrimaryKey(t => t.AracID);
            
            CreateTable(
                "dbo.Kullanicilars",
                c => new
                    {
                        KullaniciID = c.Int(nullable: false, identity: true),
                        AdSoyad = c.String(),
                        KullaniciAdi = c.String(),
                        Sifre = c.String(),
                        Rol = c.String(),
                    })
                .PrimaryKey(t => t.KullaniciID);
            
            CreateTable(
                "dbo.Musterilers",
                c => new
                    {
                        MusteriID = c.Int(nullable: false, identity: true),
                        Ad = c.String(),
                        Soyad = c.String(),
                        TcNo = c.String(),
                        Telefon = c.String(),
                        EhliyetNo = c.String(),
                        Adres = c.String(),
                        KayitTarihi = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MusteriID);
            
            CreateTable(
                "dbo.Odemelers",
                c => new
                    {
                        OdemeID = c.Int(nullable: false, identity: true),
                        RezervasyonID = c.Int(nullable: false),
                        OdemeTutari = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OdemeTarihi = c.DateTime(nullable: false),
                        OdemeTipi = c.String(),
                    })
                .PrimaryKey(t => t.OdemeID)
                .ForeignKey("dbo.Rezervasyonlars", t => t.RezervasyonID, cascadeDelete: true)
                .Index(t => t.RezervasyonID);
            
            CreateTable(
                "dbo.Rezervasyonlars",
                c => new
                    {
                        RezervasyonID = c.Int(nullable: false, identity: true),
                        MusteriID = c.Int(nullable: false),
                        AracID = c.Int(nullable: false),
                        AlisTarihi = c.DateTime(nullable: false),
                        TeslimTarihi = c.DateTime(nullable: false),
                        ToplamGun = c.Int(nullable: false),
                        ToplamTutar = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Durum = c.String(),
                    })
                .PrimaryKey(t => t.RezervasyonID)
                .ForeignKey("dbo.Araclars", t => t.AracID, cascadeDelete: true)
                .ForeignKey("dbo.Musterilers", t => t.MusteriID, cascadeDelete: true)
                .Index(t => t.MusteriID)
                .Index(t => t.AracID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Odemelers", "RezervasyonID", "dbo.Rezervasyonlars");
            DropForeignKey("dbo.Rezervasyonlars", "MusteriID", "dbo.Musterilers");
            DropForeignKey("dbo.Rezervasyonlars", "AracID", "dbo.Araclars");
            DropIndex("dbo.Rezervasyonlars", new[] { "AracID" });
            DropIndex("dbo.Rezervasyonlars", new[] { "MusteriID" });
            DropIndex("dbo.Odemelers", new[] { "RezervasyonID" });
            DropTable("dbo.Rezervasyonlars");
            DropTable("dbo.Odemelers");
            DropTable("dbo.Musterilers");
            DropTable("dbo.Kullanicilars");
            DropTable("dbo.Araclars");
        }
    }
}
