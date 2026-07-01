using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace LinuxSystemDB.ConsoleApp
{
    // Entity Framework
    // Описание сущностей / структцры таблиц
    public class Distribution
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Version { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string BasedOn { get; set; }
        public decimal? Price { get; set; }

        // Навигационные свойства 
        public ICollection<PackageVersion> PackageVersions { get; set; }
        public ICollection<InstalledPackage> InstalledPackages { get; set; }
    }

    public class Package
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Version { get; set; }
        public string License { get; set; }
        public Guid? PackageGuid { get; set; }

        public ICollection<PackageVersion> PackageVersions { get; set; }
        public ICollection<InstalledPackage> InstalledPackages { get; set; }
    }

    public class PackageVersion
    {
        public int Id { get; set; }
        public int PackageId { get; set; }
        public int DistributionId { get; set; }
        public string AvailableVersion { get; set; }
        public bool IsDefault { get; set; }

        public Package Package { get; set; }
        public Distribution Distribution { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public int Uid { get; set; }
        public string HomeDirectory { get; set; }
        public string Shell { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<InstalledPackage> InstalledPackages { get; set; }
    }

    public class InstalledPackage
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int PackageId { get; set; }
        public int DistributionId { get; set; }
        public string InstalledVersion { get; set; }
        public DateTime InstallDate { get; set; }
        public string Status { get; set; }

        public User User { get; set; }
        public Package Package { get; set; }
        public Distribution Distribution { get; set; }
    }

    // Контекст БД
    public class LinuxSystemDbContext : DbContext
    {
        private readonly string _connectionString;
        public LinuxSystemDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }
        public DbSet<Distribution> Distributions { get; set; }
        public DbSet<Package> Packages { get; set; }
        public DbSet<PackageVersion> PackageVersions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<InstalledPackage> InstalledPackages { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Distribution>(entity =>
            {
                entity.ToTable("Distributions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ReleaseDate).HasColumnName("release_date");
                entity.Property(e => e.BasedOn).HasColumnName("based_on");
                // Связи
                entity.HasMany(d => d.PackageVersions)
                      .WithOne(pv => pv.Distribution)
                      .HasForeignKey(pv => pv.DistributionId);
                entity.HasMany(d => d.InstalledPackages)
                      .WithOne(ip => ip.Distribution)
                      .HasForeignKey(ip => ip.DistributionId);
            });

            modelBuilder.Entity<Package>(entity =>
            {
                entity.ToTable("Packages");
                entity.HasKey(e => e.Id);
                // Явное указание имени
                entity.Property(e => e.PackageGuid).HasColumnName("package_guid");

                entity.HasMany(p => p.PackageVersions)
                      .WithOne(pv => pv.Package)
                      .HasForeignKey(pv => pv.PackageId);
                entity.HasMany(p => p.InstalledPackages)
                      .WithOne(ip => ip.Package)
                      .HasForeignKey(ip => ip.PackageId);
            });

            modelBuilder.Entity<PackageVersion>(entity =>
            {
                entity.ToTable("Package_Versions");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AvailableVersion).HasColumnName("available_version");
                entity.Property(e => e.IsDefault).HasColumnName("is_default");
                
                entity.HasOne(pv => pv.Package)
                      .WithMany(p => p.PackageVersions)
                      .HasForeignKey(pv => pv.PackageId);
                entity.HasOne(pv => pv.Distribution)
                      .WithMany(d => d.PackageVersions)
                      .HasForeignKey(pv => pv.DistributionId);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.HomeDirectory).HasColumnName("home_directory");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                
                entity.HasMany(u => u.InstalledPackages)
                      .WithOne(ip => ip.User)
                      .HasForeignKey(ip => ip.UserId);
            });

            modelBuilder.Entity<InstalledPackage>(entity =>
            {
                entity.ToTable("Installed_Packages");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).HasColumnName("user_id");
                entity.Property(e => e.PackageId).HasColumnName("package_id");
                entity.Property(e => e.DistributionId).HasColumnName("distribution_id");
                entity.Property(e => e.InstalledVersion).HasColumnName("installed_version");
                entity.Property(e => e.InstallDate).HasColumnName("install_date");
            });
        }
    }

    class Program
    {
        private static string _connectionString;

        static void Main(string[] args)
        {
            // Загрузка конфигурации
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration config = builder.Build();
            _connectionString = config.GetConnectionString("DefaultConnection");

            // Проверка
            if (string.IsNullOrEmpty(_connectionString))
            {
                Console.WriteLine("Ошибка: не найдена строка подключения в appsettings.json");
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Управление БД LinuxSystemDB");
                Console.WriteLine("1. Работа через ADO.NET");
                Console.WriteLine("2. Работа через Entity Framework");
                Console.WriteLine("3. Выход");
                Console.Write("Выберите вариант: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunAdoNetDemo();
                        break;
                    case "2":
                        RunEntityFrameworkDemo();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Реализация через ADO.NET 
        static void RunAdoNetDemo()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ADO.NET CRUD");
                Console.WriteLine("1. Показать все дистрибутивы");
                Console.WriteLine("2. Добавить дистрибутив");
                Console.WriteLine("3. Обновить дистрибутив");
                Console.WriteLine("4. Удалить дистрибутив");
                Console.WriteLine("5. Назад");
                Console.Write("Выберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ReadDistributionsAdo();
                        break;
                    case "2":
                        CreateDistributionAdo();
                        break;
                    case "3":
                        UpdateDistributionAdo();
                        break;
                    case "4":
                        DeleteDistributionAdo();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // SELECT
        static void ReadDistributionsAdo()
        {
            Console.Clear();
            Console.WriteLine("Список дистрибутивов");
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                // Фактические имена столбцов из БД release_date, based_on
                string sql = "SELECT Id, Name, Version, release_date AS ReleaseDate, based_on AS BasedOn, Price FROM Distributions";
                using (var command = new SqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"ID: {reader["Id"]}, Name: {reader["Name"]}, Version: {reader["Version"]}, " +
                                          $"Release: {reader["ReleaseDate"]?.ToString() ?? "NULL"}, BasedOn: {reader["BasedOn"]?.ToString() ?? "NULL"}, " +
                                          $"Price: {reader["Price"]?.ToString() ?? "NULL"}");
                    }
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // INSERT
        static void CreateDistributionAdo()
        {
            Console.Clear();
            Console.WriteLine("Добавление нового дистрибутива");
            Console.Write("Название: ");
            string name = Console.ReadLine();
            Console.Write("Версия: ");
            string version = Console.ReadLine();
            Console.Write("Дата релиза (ГГГГ-ММ-ДД, или оставьте пустым): ");
            string releaseDate = Console.ReadLine();
            Console.Write("Основан на (или оставьте пустым): ");
            string basedOn = Console.ReadLine();
            Console.Write("Цена (или оставьте пустым): ");
            string price = Console.ReadLine();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO Distributions (Name, Version, release_date, based_on, Price) 
                               VALUES (@Name, @Version, @ReleaseDate, @BasedOn, @Price)";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Version", version);
                    command.Parameters.AddWithValue("@ReleaseDate", string.IsNullOrEmpty(releaseDate) ? (object)DBNull.Value : DateTime.Parse(releaseDate));
                    command.Parameters.AddWithValue("@BasedOn", string.IsNullOrEmpty(basedOn) ? (object)DBNull.Value : basedOn);
                    command.Parameters.AddWithValue("@Price", string.IsNullOrEmpty(price) ? (object)DBNull.Value : decimal.Parse(price));

                    int rows = command.ExecuteNonQuery();
                    Console.WriteLine($"Добавлено строк: {rows}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // UPDATE
        static void UpdateDistributionAdo()
        {
            Console.Clear();
            Console.WriteLine("Обновление дистрибутива");
            Console.Write("Введите ID дистрибутива для обновления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadKey();
                return;
            }

            Console.Write("Новое название (или оставьте пустым): ");
            string name = Console.ReadLine();
            Console.Write("Новая версия (или оставьте пустым): ");
            string version = Console.ReadLine();

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = "UPDATE Distributions SET Name = @Name, Version = @Version WHERE Id = @Id";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", string.IsNullOrEmpty(name) ? (object)DBNull.Value : name);
                    command.Parameters.AddWithValue("@Version", string.IsNullOrEmpty(version) ? (object)DBNull.Value : version);
                    command.Parameters.AddWithValue("@Id", id);

                    int rows = command.ExecuteNonQuery();
                    Console.WriteLine($"Обновлено строк: {rows}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // DELETE
        static void DeleteDistributionAdo()
        {
            Console.Clear();
            Console.WriteLine("Удаление дистрибутива");
            Console.Write("Введите ID дистрибутива для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadKey();
                return;
            }

            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Distributions WHERE Id = @Id";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int rows = command.ExecuteNonQuery();
                    Console.WriteLine($"Удалено строк: {rows}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // Реализация через EF
        static void RunEntityFrameworkDemo()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Entity Framework CRUD");
                Console.WriteLine("1. Показать все пакеты");
                Console.WriteLine("2. Добавить пакет");
                Console.WriteLine("3. Обновить пакет");
                Console.WriteLine("4. Удалить пакет");
                Console.WriteLine("5. Показать пользователей с установками");
                Console.WriteLine("6. Назад");
                Console.Write("Выберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ReadPackagesEf();
                        break;
                    case "2":
                        CreatePackageEf();
                        break;
                    case "3":
                        UpdatePackageEf();
                        break;
                    case "4":
                        DeletePackageEf();
                        break;
                    case "5":
                        ShowUsersWithInstallationsEf();
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Чтение
        static void ReadPackagesEf()
        {
            Console.Clear();
            Console.WriteLine("Список пакетов");
            using (var context = new LinuxSystemDbContext(_connectionString))
            {
                var packages = context.Packages.ToList();
                foreach (var p in packages)
                {
                    Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Version: {p.Version}, License: {p.License ?? "NULL"}, GUID: {p.PackageGuid}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // Создание
        static void CreatePackageEf()
        {
            Console.Clear();
            Console.WriteLine("Добавление нового пакета");
            Console.Write("Название: ");
            string name = Console.ReadLine();
            Console.Write("Описание: ");
            string description = Console.ReadLine();
            Console.Write("Версия: ");
            string version = Console.ReadLine();
            Console.Write("Лицензия: ");
            string license = Console.ReadLine();

            var package = new Package
            {
                Name = name,
                Description = description,
                Version = version,
                License = license,
                PackageGuid = Guid.NewGuid()
            };

            using (var context = new LinuxSystemDbContext(_connectionString))
            {
                context.Packages.Add(package);
                int rows = context.SaveChanges();
                Console.WriteLine($"Добавлено записей: {rows}");
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // Обновление
        static void UpdatePackageEf()
        {
            Console.Clear();
            Console.WriteLine("Обновление пакета (EF)");
            Console.Write("Введите ID пакета для обновления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadKey();
                return;
            }

            using (var context = new LinuxSystemDbContext(_connectionString))
            {
                var package = context.Packages.Find(id);
                if (package == null)
                {
                    Console.WriteLine("Пакет не найден.");
                    Console.ReadKey();
                    return;
                }

                Console.Write($"Новое название (было: {package.Name}): ");
                string name = Console.ReadLine();
                if (!string.IsNullOrEmpty(name)) package.Name = name;

                Console.Write($"Новая версия (было: {package.Version}): ");
                string version = Console.ReadLine();
                if (!string.IsNullOrEmpty(version)) package.Version = version;

                context.SaveChanges();
                Console.WriteLine("Пакет обновлён.");
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // Удаление
        static void DeletePackageEf()
        {
            Console.Clear();
            Console.WriteLine("Удаление пакета");
            Console.Write("Введите ID пакета для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Неверный ID.");
                Console.ReadKey();
                return;
            }

            using (var context = new LinuxSystemDbContext(_connectionString))
            {
                var package = context.Packages.Find(id);
                if (package == null)
                {
                    Console.WriteLine("Пакет не найден.");
                    Console.ReadKey();
                    return;
                }

                context.Packages.Remove(package);
                int rows = context.SaveChanges();
                Console.WriteLine($"Удалено записей: {rows}");
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        // JOIN через EF
        static void ShowUsersWithInstallationsEf()
        {
            Console.Clear();
            Console.WriteLine("Пользователи и их установки");
            using (var context = new LinuxSystemDbContext(_connectionString))
            {
                var query = from u in context.Users
                            join ip in context.InstalledPackages on u.Id equals ip.UserId into installations
                            from ip in installations.DefaultIfEmpty()
                            join p in context.Packages on ip.PackageId equals p.Id into packages
                            from p in packages.DefaultIfEmpty()
                            select new
                            {
                                Username = u.Username,
                                PackageName = p != null ? p.Name : "Нет установок",
                                InstallDate = ip != null ? ip.InstallDate : (DateTime?)null,
                                Status = ip != null ? ip.Status : "—"
                            };

                foreach (var item in query)
                {
                    Console.WriteLine($"User: {item.Username}, Package: {item.PackageName}, Date: {item.InstallDate?.ToString() ?? "—"}, Status: {item.Status}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }
}