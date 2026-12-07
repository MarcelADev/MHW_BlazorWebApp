using MHWApp.Library.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MHWApp.Api.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : IdentityDbContext<Player, IdentityRole<int>, int>(options)
    {
        public required DbSet<Player> Players { get; set; }
        public required DbSet<Category> Categories { get; set; }
        public required DbSet<Monster> Monsters { get; set; }
        public required DbSet<MiscCategory> MiscCategories { get; set; }
        public required DbSet<GameExtension> GameExtensions { get; set; }
        public required DbSet<GameExtensionCategory> GameExtensionCategories { get; set; }
        public required DbSet<GameExtensionMiscMaterial> GameExtensionMiscMaterials { get; set; }
        public required DbSet<GameExtensionWeaponType> GameExtensionWeaponTypes { get; set; }

        public required DbSet<BaseMonsterMaterial> BaseMonsterMaterials { get; set; }
        public required DbSet<Material> Materials { get; set; }
        public required DbSet<MaterialIcon> MaterialIcons { get; set; }
        public required DbSet<MonsterMaterial> MonsterMaterials { get; set; }
        public required DbSet<SharedMonsterMaterial> SharedMonsterMaterials { get; set; }
        public required DbSet<MonsterSharedMonsterMaterial> MonsterSharedMonsterMaterials { get; set; }
        public required DbSet<MiscMaterial> MiscMaterials { get; set; }

        public required DbSet<Hunter> Hunters { get; set; }
        public required DbSet<HunterMaterial> HunterMaterials { get; set; }
        public required DbSet<HunterWeapon> HunterWeapons { get; set; }
        public required DbSet<HunterArmor> HunterArmors { get; set; }

        public required DbSet<Weapon> Weapons { get; set; }
        public required DbSet<WeaponType> WeaponTypes { get; set; }
        public required DbSet<WeaponMaterial> WeaponMaterials { get; set; }

        public required DbSet<ArmorSet> ArmorSets { get; set; }
        public required DbSet<Armor> Armors { get; set; }
        public required DbSet<ArmorMaterial> ArmorMaterials { get; set; }
        public required DbSet<ArmorBonus> ArmorBonuses { get; set; }

        public required DbSet<Session> Sessions { get; set; }
        public required DbSet<LootTable> LootTables { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Type).IsRequired();
                entity.HasOne(c => c.Monster)
                    .WithOne(m => m.Category)
                    .HasForeignKey<Monster>(m => m.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(c => c.MiscCategory)
                    .WithOne(m => m.Category)
                    .HasForeignKey<MiscCategory>(m => m.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(c => c.ArmorSet)
                    .WithOne(a => a.Category)
                    .HasForeignKey<ArmorSet>(a => a.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<WeaponType>().HasData(
                new WeaponType { Id = 1, Name = "Great Sword" },
                new WeaponType { Id = 2, Name = "Long Sword" },
                new WeaponType { Id = 3, Name = "Sword and Shield" },
                new WeaponType { Id = 4, Name = "Dual Blades" },
                new WeaponType { Id = 5, Name = "Hammer" },
                new WeaponType { Id = 6, Name = "Hunting Horn" },
                new WeaponType { Id = 7, Name = "Lance" },
                new WeaponType { Id = 8, Name = "Gunlance" },
                new WeaponType { Id = 9, Name = "Switch Axe" },
                new WeaponType { Id = 10, Name = "Charge Blade" },
                new WeaponType { Id = 11, Name = "Insect Glaive" },
                new WeaponType { Id = 12, Name = "Light Bowgun" },
                new WeaponType { Id = 13, Name = "Heavy Bowgun" },
                new WeaponType { Id = 14, Name = "Bow" });

            modelBuilder.Entity<Monster>(entity =>
            {
                entity.HasKey(m => m.CategoryId);
                entity.HasOne(m => m.EvolutionParent)
                    .WithMany(m => m.Evolutions)
                    .HasForeignKey(m => m.EvolutionOf)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MiscCategory>()
                .HasKey(m => m.CategoryId);

            modelBuilder.Entity<ArmorSet>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => a.CategoryId).IsUnique();
                entity.HasOne(a => a.Bonus)
                    .WithMany(b => b.ArmorSets)
                    .HasForeignKey(a => a.BonusId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<GameExtensionCategory>(entity =>
            {
                entity.HasKey(x => new { x.GameExtensionId, x.CategoryId });
                entity.HasOne(x => x.GameExtension)
                    .WithMany(e => e.Categories)
                    .HasForeignKey(x => x.GameExtensionId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.Category)
                    .WithMany(c => c.GameExtensions)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<GameExtensionMiscMaterial>(entity =>
            {
                entity.HasKey(x => new { x.GameExtensionId, x.MiscellaneousMaterialId });
                entity.HasOne(x => x.GameExtension)
                    .WithMany(e => e.MiscMaterials)
                    .HasForeignKey(x => x.GameExtensionId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.MiscellaneousMaterial)
                    .WithMany(m => m.GameExtensions)
                    .HasForeignKey(x => x.MiscellaneousMaterialId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<GameExtensionWeaponType>(entity =>
            {
                entity.HasKey(x => new { x.GameExtensionId, x.WeaponTypeId });
                entity.HasOne(x => x.GameExtension)
                    .WithMany(e => e.WeaponTypes)
                    .HasForeignKey(x => x.GameExtensionId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(x => x.WeaponType)
                    .WithMany(w => w.GameExtensions)
                    .HasForeignKey(x => x.WeaponTypeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Material>(entity =>
            {
                entity.Property(m => m.Type).IsRequired();
                entity.HasOne(m => m.Icon)
                    .WithMany(i => i.Materials)
                    .HasForeignKey(m => m.IconId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MonsterMaterial>(entity =>
            {
                entity.HasKey(m => m.MaterialId);
                entity.HasIndex(m => new { m.MonsterId, m.BaseMonsterMaterialId }).IsUnique();
                entity.HasOne(m => m.Material)
                    .WithMany(m => m.MonsterMaterials)
                    .HasForeignKey(m => m.MaterialId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.Monster)
                    .WithMany(m => m.Materials)
                    .HasForeignKey(m => m.MonsterId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.BaseMonsterMaterial)
                    .WithMany(m => m.MonsterMaterials)
                    .HasForeignKey(m => m.BaseMonsterMaterialId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SharedMonsterMaterial>(entity =>
            {
                entity.HasKey(m => m.MaterialId);
                entity.HasOne(m => m.Material)
                    .WithMany(m => m.SharedMonsterMaterial)
                    .HasForeignKey(m => m.MaterialId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MonsterSharedMonsterMaterial>(entity =>
            {
                entity.HasKey(m => new { m.MonsterId, m.SharedMonsterMaterialId });
                entity.HasOne(m => m.Monster)
                    .WithMany(m => m.SharedMaterials)
                    .HasForeignKey(m => m.MonsterId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.SharedMonsterMaterial)
                    .WithMany(m => m.Monsters)
                    .HasForeignKey(m => m.SharedMonsterMaterialId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<MiscMaterial>(entity =>
            {
                entity.HasKey(m => m.MaterialId);
                entity.HasOne(m => m.Material)
                    .WithMany(m => m.MiscMaterials)
                    .HasForeignKey(m => m.MaterialId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.MiscCategory)
                    .WithMany(c => c.Materials)
                    .HasForeignKey(m => m.MiscCategoryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Weapon>(entity =>
            {
                entity.HasKey(w => w.Id);
                entity.HasOne(w => w.Category)
                    .WithMany()
                    .HasForeignKey(w => w.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(w => w.WeaponType)
                    .WithMany()
                    .HasForeignKey(w => w.WeaponTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(w => w.Predecessor)
                    .WithMany()
                    .HasForeignKey(w => w.PredecessorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<WeaponMaterial>(entity =>
            {
                entity.HasKey(m => new { m.WeaponId, m.MaterialId });
                entity.Property(m => m.Quantity).HasDefaultValue(0);
                entity.HasOne(m => m.Weapon)
                    .WithMany(w => w.Materials)
                    .HasForeignKey(m => m.WeaponId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.Material)
                    .WithMany(m => m.WeaponMaterials)
                    .HasForeignKey(m => m.MaterialId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Armor>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasOne(a => a.ArmorSet)
                    .WithMany(s => s.Armors)
                    .HasForeignKey(a => a.ArmorSetId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(a => a.Bonus)
                    .WithMany(b => b.Armors)
                    .HasForeignKey(a => a.BonusId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<ArmorMaterial>(entity =>
            {
                entity.HasKey(m => new { m.ArmorId, m.MaterialId });
                entity.Property(m => m.Quantity).HasDefaultValue(0);
                entity.HasOne(m => m.Armor)
                    .WithMany(a => a.Materials)
                    .HasForeignKey(m => m.ArmorId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.Material)
                    .WithMany(m => m.ArmorMaterials)
                    .HasForeignKey(m => m.MaterialId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Hunter>(entity =>
            {
                entity.HasKey(h => h.Id);
                entity.HasOne(h => h.User)
                    .WithMany()
                    .HasForeignKey(h => h.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(h => h.Session)
                    .WithMany(s => s.Hunters)
                    .HasForeignKey(h => h.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(h => h.WeaponType)
                    .WithMany()
                    .HasForeignKey(h => h.WeaponTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HunterMaterial>(entity =>
            {
                entity.HasKey(m => new { m.HunterId, m.MaterialId });
                entity.Property(m => m.Quantity).HasDefaultValue(0);
                entity.HasOne(m => m.Hunter).WithMany(h => h.Materials).HasForeignKey(m => m.HunterId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.Material).WithMany(m => m.HunterMaterials).HasForeignKey(m => m.MaterialId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HunterWeapon>(entity =>
            {
                entity.HasKey(w => new { w.HunterId, w.WeaponId });
                entity.Property(w => w.Quantity).HasDefaultValue(0);
                entity.HasOne(w => w.Hunter).WithMany(h => h.Weapons).HasForeignKey(w => w.HunterId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(w => w.Weapon).WithMany().HasForeignKey(w => w.WeaponId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HunterArmor>(entity =>
            {
                entity.HasKey(a => new { a.HunterId, a.ArmorId });
                entity.Property(a => a.Quantity).HasDefaultValue(0);
                entity.HasOne(a => a.Hunter).WithMany(h => h.Armors).HasForeignKey(a => a.HunterId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(a => a.Armor).WithMany().HasForeignKey(a => a.ArmorId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LootTable>(entity =>
            {
                entity.HasKey(l => new { l.MonsterId, l.Difficulty });
                entity.Property(l => l.Difficulty).HasDefaultValue(1);
                entity.HasOne(l => l.Monster)
                    .WithMany(m => m.LootTables)
                    .HasForeignKey(l => l.MonsterId)
                    .OnDelete(DeleteBehavior.Cascade);

                ConfigureLootMaterial(entity, nameof(LootTable.One));
                ConfigureLootMaterial(entity, nameof(LootTable.Two));
                ConfigureLootMaterial(entity, nameof(LootTable.Three));
                ConfigureLootMaterial(entity, nameof(LootTable.Four));
                ConfigureLootMaterial(entity, nameof(LootTable.Five));
                ConfigureLootMaterial(entity, nameof(LootTable.Six));
                ConfigureLootMaterial(entity, nameof(LootTable.Seven));
                ConfigureLootMaterial(entity, nameof(LootTable.Eight));
                ConfigureLootMaterial(entity, nameof(LootTable.Nine));
                ConfigureLootMaterial(entity, nameof(LootTable.Ten));
                ConfigureLootMaterial(entity, nameof(LootTable.Eleven));
                ConfigureLootMaterial(entity, nameof(LootTable.Twelve));
                ConfigureLootMaterial(entity, nameof(LootTable.HeadBroken));
                ConfigureLootMaterial(entity, nameof(LootTable.LegBroken));
                ConfigureLootMaterial(entity, nameof(LootTable.TailBroken));
            });
        }

        private static void ConfigureLootMaterial(EntityTypeBuilder<LootTable> entity, string property)
        {
            entity.HasOne<Material>()
                .WithMany()
                .HasForeignKey(property)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
