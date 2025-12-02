using Microsoft.EntityFrameworkCore;
using EcoTrack.Models;

namespace EcoTrack.Data;

public class EcoTrackContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Activity> Activities { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<UserBadge> UserBadges { get; set; }
    public DbSet<Challenge> Challenges { get; set; }
    public DbSet<UserChallenge> UserChallenges { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<UserRecommendation> UserRecommendations { get; set; }

    public EcoTrackContext(DbContextOptions<EcoTrackContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User relationships
        modelBuilder.Entity<Activity>()
            .HasOne(a => a.User)
            .WithMany(u => u.Activities)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserBadge>()
            .HasOne(ub => ub.User)
            .WithMany(u => u.UserBadges)
            .HasForeignKey(ub => ub.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserBadge>()
            .HasOne(ub => ub.Badge)
            .WithMany(b => b.UserBadges)
            .HasForeignKey(ub => ub.BadgeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserChallenge>()
            .HasOne(uc => uc.User)
            .WithMany(u => u.UserChallenges)
            .HasForeignKey(uc => uc.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserChallenge>()
            .HasOne(uc => uc.Challenge)
            .WithMany(c => c.UserChallenges)
            .HasForeignKey(uc => uc.ChallengeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserRecommendation>()
            .HasOne(ur => ur.User)
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserRecommendation>()
            .HasOne(ur => ur.Recommendation)
            .WithMany(r => r.UserRecommendations)
            .HasForeignKey(ur => ur.RecommendationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed initial badges
        SeedBadges(modelBuilder);
        SeedRecommendations(modelBuilder);
    }

    private void SeedBadges(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Badge>().HasData(
            new Badge { Id = 1, Name = "Premier Pas", Description = "Première activité enregistrée", IconName = "first_step", Category = BadgeCategory.Demarrage, XpReward = 100 },
            new Badge { Id = 2, Name = "Semaine Verte", Description = "7 jours consécutifs d'utilisation", IconName = "week", Category = BadgeCategory.Demarrage, XpReward = 100 },
            new Badge { Id = 3, Name = "Éco-Guerrier", Description = "30 jours consécutifs", IconName = "warrior", Category = BadgeCategory.Demarrage, XpReward = 150 },
            new Badge { Id = 4, Name = "Centenaire", Description = "100 activités enregistrées", IconName = "hundred", Category = BadgeCategory.Demarrage, XpReward = 200 },
            new Badge { Id = 5, Name = "Réduction -20%", Description = "Réduire son empreinte de 20%", IconName = "reduce_20", Category = BadgeCategory.Performance, XpReward = 150 },
            new Badge { Id = 6, Name = "Réduction -50%", Description = "Réduire son empreinte de 50%", IconName = "reduce_50", Category = BadgeCategory.Performance, XpReward = 300 },
            new Badge { Id = 7, Name = "Champion Transport", Description = "30 trajets éco-responsables", IconName = "transport_champ", Category = BadgeCategory.Performance, XpReward = 200 },
            new Badge { Id = 8, Name = "Végétarien du Mois", Description = "30 repas végétariens en un mois", IconName = "vegan", Category = BadgeCategory.Performance, XpReward = 250 },
            new Badge { Id = 9, Name = "Maître des Défis", Description = "Compléter 10 défis", IconName = "challenge_master", Category = BadgeCategory.Special, XpReward = 500 },
            new Badge { Id = 10, Name = "Éco-Héros", Description = "60 jours sous l'objectif", IconName = "hero", Category = BadgeCategory.Special, XpReward = 1000 }
        );
    }

    private void SeedRecommendations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recommendation>().HasData(
            new Recommendation { Id = 1, Title = "Utilisez le bus", Description = "Privilégiez le bus pour vos trajets domicile-travail", Category = ActivityCategory.Transport, PotentialImpact = 2.5, Difficulty = DifficultyLevel.Facile },
            new Recommendation { Id = 2, Title = "Covoiturage hebdomadaire", Description = "Organisez un covoiturage 3 fois par semaine", Category = ActivityCategory.Transport, PotentialImpact = 4.0, Difficulty = DifficultyLevel.Moyen },
            new Recommendation { Id = 3, Title = "Réduisez la viande rouge", Description = "Limitez à 2 repas de viande rouge par semaine", Category = ActivityCategory.Alimentation, PotentialImpact = 12.0, Difficulty = DifficultyLevel.Moyen },
            new Recommendation { Id = 4, Title = "Achetez local", Description = "Privilégiez les produits du marché local", Category = ActivityCategory.Alimentation, PotentialImpact = 3.0, Difficulty = DifficultyLevel.Facile },
            new Recommendation { Id = 5, Title = "Débranchez les appareils", Description = "Débranchez les appareils en veille la nuit", Category = ActivityCategory.Energie, PotentialImpact = 2.0, Difficulty = DifficultyLevel.Facile },
            new Recommendation { Id = 6, Title = "Passez aux LED", Description = "Remplacez 5 ampoules par des LED", Category = ActivityCategory.Energie, PotentialImpact = 5.0, Difficulty = DifficultyLevel.Facile },
            new Recommendation { Id = 7, Title = "Compostez", Description = "Démarrez un compost pour déchets organiques", Category = ActivityCategory.Dechets, PotentialImpact = 3.5, Difficulty = DifficultyLevel.Moyen },
            new Recommendation { Id = 8, Title = "Sacs réutilisables", Description = "Utilisez des sacs réutilisables pour vos courses", Category = ActivityCategory.Dechets, PotentialImpact = 1.5, Difficulty = DifficultyLevel.Facile }
        );
    }
}
