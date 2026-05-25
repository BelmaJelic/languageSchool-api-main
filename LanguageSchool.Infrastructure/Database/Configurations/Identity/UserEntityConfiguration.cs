namespace LanguageSchool.Infrastructure.Database.Configurations.Identity;

public sealed class UserEntityConfiguration : IEntityTypeConfiguration<LanguageSchoolUserEntity>
{
    public void Configure(EntityTypeBuilder<LanguageSchoolUserEntity> b)
    {
        b.ToTable("Users");

        b.HasKey(x => x.Id);

        b.HasIndex(x => x.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        b.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(200);

        b.Property(x => x.PasswordHash)
            .IsRequired();

        b.Property(x => x.Firstname)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.FirstnameMaxLength);

        b.Property(x => x.Lastname)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.LastnameMaxLength);

        // Additional properties from old project
        b.Property(x => x.Username)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.UsernameMaxLength);

        b.HasIndex(x => x.Username);

        b.Property(x => x.ProfileImagePath)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.ProfileImagePathMaxLength);

        b.Property(x => x.Address)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.AddressMaxLength);

        b.Property(x => x.PhoneNumber)
            .HasMaxLength(LanguageSchoolUserEntity.Constraints.PhoneMaxLength);

        // Roles
        b.Property(x => x.IsAdmin)
            .HasDefaultValue(false);

        b.Property(x => x.IsManager)
            .HasDefaultValue(false);

        b.Property(x => x.IsEmployee)
            .HasDefaultValue(true); // Default: regular user

        b.Property(x => x.TokenVersion)
            .HasDefaultValue(0);

        b.Property(x => x.IsEnabled)
            .HasDefaultValue(true);

        // Navigation
        b.HasMany(x => x.RefreshTokens)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);

        // City relationship
        b.HasOne(x => x.City)
            .WithMany()
            .HasForeignKey(x => x.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}