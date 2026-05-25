namespace LanguageSchool.Infrastructure.Database.Seeders;

public partial class StaticDataSeeder
{
    private static readonly System.DateTime SeedDate =
        new System.DateTime(2022, 4, 13, 1, 22, 18, 866, System.DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        // Static data is added in the migration
        // if it does not exist in the DB at the time of creating the migration
        // example of static data: roles, countries, etc.

        // TODO: Add static data seeding here
    }
}