using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CarShowroom.Models;
using CarShowroom.Models.Enums;

namespace CarShowroom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<CarBrand> CarBrands { get; set; }
        public DbSet<CarCategory> CarCategories { get; set; }
        public DbSet<CarModel> CarModels { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<VehicleOwnership> VehicleOwnerships { get; set; }
        public DbSet<Warranty> Warranties { get; set; }
        public DbSet<WarrantyRequest> WarrantyRequests { get; set; }
        public DbSet<MaintenanceAppointment> MaintenanceAppointments { get; set; }
        public DbSet<MaintenanceHistory> MaintenanceHistories { get; set; }

        public async Task RefreshExpiredWarrantiesAsync()
        {
            var today = DateTime.Today;
            await Warranties
                .Where(w => w.Status == WarrantyStatus.ConHan && w.EndDate < today)
                .ExecuteUpdateAsync(s => s.SetProperty(w => w.Status, WarrantyStatus.HetHan));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("NguoiDung");
                entity.Property(e => e.Id).HasColumnName("MaNguoiDung");
                entity.Property(e => e.FullName).HasColumnName("HoTen");
                entity.Property(e => e.Address).HasColumnName("DiaChi");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.IsActive).HasColumnName("TrangThaiHoatDong");
                entity.Property(e => e.UserName).HasColumnName("TenDangNhap");
                entity.Property(e => e.NormalizedUserName).HasColumnName("TenDangNhapChuanHoa");
                entity.Property(e => e.Email).HasColumnName("Email");
                entity.Property(e => e.NormalizedEmail).HasColumnName("EmailChuanHoa");
                entity.Property(e => e.EmailConfirmed).HasColumnName("DaXacNhanEmail");
                entity.Property(e => e.PasswordHash).HasColumnName("MatKhauMaHoa");
                entity.Property(e => e.SecurityStamp).HasColumnName("TemBaoMat");
                entity.Property(e => e.ConcurrencyStamp).HasColumnName("TemDongBo");
                entity.Property(e => e.PhoneNumber).HasColumnName("SoDienThoai");
                entity.Property(e => e.PhoneNumberConfirmed).HasColumnName("DaXacNhanSDT");
                entity.Property(e => e.TwoFactorEnabled).HasColumnName("BaoMatHaiLop");
                entity.Property(e => e.LockoutEnd).HasColumnName("ThoiGianKetThucKhoa");
                entity.Property(e => e.LockoutEnabled).HasColumnName("ChoPhepKhoa");
                entity.Property(e => e.AccessFailedCount).HasColumnName("SoLanDangNhapSai");

                entity.HasIndex(e => e.NormalizedUserName)
                      .IsUnique()
                      .HasDatabaseName("UserNameIndex")
                      .HasFilter("[TenDangNhapChuanHoa] IS NOT NULL");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(entity =>
            {
                entity.ToTable("VaiTro");
                entity.Property(e => e.Id).HasColumnName("MaVaiTro");
                entity.Property(e => e.Name).HasColumnName("TenVaiTro");
                entity.Property(e => e.NormalizedName).HasColumnName("TenVaiTroChuanHoa");
                entity.Property(e => e.ConcurrencyStamp).HasColumnName("TemDongBo");

                entity.HasIndex(e => e.NormalizedName)
                      .IsUnique()
                      .HasDatabaseName("RoleNameIndex")
                      .HasFilter("[TenVaiTroChuanHoa] IS NOT NULL");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("VaiTroNguoiDung");
                entity.Property(e => e.UserId).HasColumnName("MaNguoiDung");
                entity.Property(e => e.RoleId).HasColumnName("MaVaiTro");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("QuyenNguoiDung");
                entity.Property(e => e.Id).HasColumnName("MaQuyen");
                entity.Property(e => e.UserId).HasColumnName("MaNguoiDung");
                entity.Property(e => e.ClaimType).HasColumnName("LoaiQuyen");
                entity.Property(e => e.ClaimValue).HasColumnName("GiaTriQuyen");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("DangNhapNguoiDung");
                entity.Property(e => e.LoginProvider).HasColumnName("NhaCungCap");
                entity.Property(e => e.ProviderKey).HasColumnName("KhoaNhaCungCap");
                entity.Property(e => e.ProviderDisplayName).HasColumnName("TenHienThi");
                entity.Property(e => e.UserId).HasColumnName("MaNguoiDung");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("QuyenVaiTro");
                entity.Property(e => e.Id).HasColumnName("MaQuyenVaiTro");
                entity.Property(e => e.RoleId).HasColumnName("MaVaiTro");
                entity.Property(e => e.ClaimType).HasColumnName("LoaiQuyen");
                entity.Property(e => e.ClaimValue).HasColumnName("GiaTriQuyen");
            });

            builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("TokenNguoiDung");
                entity.Property(e => e.UserId).HasColumnName("MaNguoiDung");
                entity.Property(e => e.LoginProvider).HasColumnName("NhaCungCap");
                entity.Property(e => e.Name).HasColumnName("TenToken");
                entity.Property(e => e.Value).HasColumnName("GiaTriToken");
            });

            builder.Entity<Customer>().ToTable("KhachHang");
            builder.Entity<CarBrand>().ToTable("HangXe");
            builder.Entity<CarCategory>().ToTable("LoaiXe");
            builder.Entity<CarModel>().ToTable("DongXe");
            builder.Entity<Car>().ToTable("Xe");
            builder.Entity<Order>().ToTable("DonHang");
            builder.Entity<VehicleOwnership>().ToTable("SoHuuXe");
            builder.Entity<Warranty>().ToTable("BaoHanh");
            builder.Entity<WarrantyRequest>().ToTable("YeuCauBaoHanh");
            builder.Entity<MaintenanceAppointment>().ToTable("LichBaoDuong");
            builder.Entity<MaintenanceHistory>().ToTable("LichSuBaoDuong");

            builder.Entity<Customer>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaKhachHang");
                entity.Property(e => e.UserId).HasColumnName("MaNguoiDung");
                entity.Property(e => e.FullName).HasColumnName("HoTen");
                entity.Property(e => e.Email).HasColumnName("Email");
                entity.Property(e => e.PhoneNumber).HasColumnName("SoDienThoai");
                entity.Property(e => e.Address).HasColumnName("DiaChi");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasOne(e => e.User)
                      .WithOne()
                      .HasForeignKey<Customer>(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CarBrand>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaHang");
                entity.Property(e => e.Name).HasColumnName("TenHang");
                entity.Property(e => e.LogoUrl).HasColumnName("DuongDanLogo");
                entity.Property(e => e.Description).HasColumnName("MoTa");
                entity.Property(e => e.IsActive).HasColumnName("TrangThaiHoatDong");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");

                entity.HasIndex(e => e.Name).IsUnique();
            });

            builder.Entity<CarCategory>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaLoai");
                entity.Property(e => e.Name).HasColumnName("TenLoai");
                entity.Property(e => e.Description).HasColumnName("MoTa");
                entity.Property(e => e.IsActive).HasColumnName("TrangThaiHoatDong");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");

                entity.HasIndex(e => e.Name).IsUnique();
            });

            builder.Entity<CarModel>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaDongXe");
                entity.Property(e => e.BrandId).HasColumnName("MaHang");
                entity.Property(e => e.CategoryId).HasColumnName("MaLoai");
                entity.Property(e => e.Name).HasColumnName("TenDongXe");
                entity.Property(e => e.IsActive).HasColumnName("TrangThaiHoatDong");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");

                entity.HasOne(e => e.Brand)
                      .WithMany(b => b.CarModels)
                      .HasForeignKey(e => e.BrandId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Category)
                      .WithMany(c => c.CarModels)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Car>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaXe");
                entity.Property(e => e.CarCode).HasColumnName("MaCodeXe");
                entity.Property(e => e.Name).HasColumnName("TenXe");
                entity.Property(e => e.BrandId).HasColumnName("MaHang");
                entity.Property(e => e.CategoryId).HasColumnName("MaLoai");
                entity.Property(e => e.ModelId).HasColumnName("MaDongXe");
                entity.Property(e => e.Version).HasColumnName("PhienBan");
                entity.Property(e => e.Year).HasColumnName("NamSanXuat");
                entity.Property(e => e.Color).HasColumnName("MauSac");
                entity.Property(e => e.Price).HasColumnName("GiaBan").HasColumnType("decimal(18,0)");
                entity.Property(e => e.Seats).HasColumnName("SoChoNgoi");
                entity.Property(e => e.Transmission).HasColumnName("HopSo");
                entity.Property(e => e.FuelType).HasColumnName("NhienLieu");
                entity.Property(e => e.Engine).HasColumnName("DongCo");
                entity.Property(e => e.VIN).HasColumnName("SoVIN");
                entity.Property(e => e.ChassisNumber).HasColumnName("SoKhung");
                entity.Property(e => e.EngineNumber).HasColumnName("SoMay");
                entity.Property(e => e.ImageUrl).HasColumnName("DuongDanAnh");
                entity.Property(e => e.Description).HasColumnName("MoTa");
                entity.Property(e => e.Status).HasColumnName("TrangThai");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.CarCode).IsUnique();
                entity.HasIndex(e => e.VIN).IsUnique().HasFilter("[SoVIN] IS NOT NULL");
                entity.HasIndex(e => e.BrandId);
                entity.HasIndex(e => e.CategoryId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.Year);

                entity.HasOne(e => e.Brand)
                      .WithMany(b => b.Cars)
                      .HasForeignKey(e => e.BrandId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Category)
                      .WithMany(c => c.Cars)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CarModel)
                      .WithMany(m => m.Cars)
                      .HasForeignKey(e => e.ModelId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Order>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaDonHang");
                entity.Property(e => e.OrderCode).HasColumnName("MaCodeDonHang");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.CustomerName).HasColumnName("TenKhachHang");
                entity.Property(e => e.CustomerPhone).HasColumnName("SoDienThoai");
                entity.Property(e => e.CustomerEmail).HasColumnName("EmailKhachHang");
                entity.Property(e => e.CustomerAddress).HasColumnName("DiaChiKhachHang");
                entity.Property(e => e.DesiredColor).HasColumnName("MauMongMuon");
                entity.Property(e => e.PaymentMethod).HasColumnName("PhuongThucThanhToan");
                entity.Property(e => e.Notes).HasColumnName("GhiChu");
                entity.Property(e => e.AdminNotes).HasColumnName("GhiChuAdmin");
                entity.Property(e => e.CancelReason).HasColumnName("LyDoHuy");
                entity.Property(e => e.Status).HasColumnName("TrangThai");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");
                entity.Property(e => e.CancelRequestReason).HasColumnName("LyDoYeuCauHuy");
                entity.Property(e => e.CancelRequestedAt).HasColumnName("NgayYeuCauHuy");
                entity.Property(e => e.IsCancelRequested).HasColumnName("DaYeuCauHuy");

                entity.HasIndex(e => e.OrderCode).IsUnique();
                entity.HasIndex(e => e.CustomerId);
                entity.HasIndex(e => e.CarId);
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<VehicleOwnership>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaSoHuu");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.OrderId).HasColumnName("MaDonHang");
                entity.Property(e => e.LicensePlate).HasColumnName("BienSoXe");
                entity.Property(e => e.PurchaseDate).HasColumnName("NgayMua");
                entity.Property(e => e.DeliveryDate).HasColumnName("NgayBanGiao");
                entity.Property(e => e.PurchasePrice).HasColumnName("GiaMua").HasColumnType("decimal(18,0)");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.CarId).IsUnique();
                entity.HasIndex(e => e.OrderId).IsUnique();
                entity.HasIndex(e => e.CustomerId);
                entity.HasIndex(e => e.LicensePlate).HasFilter("[BienSoXe] IS NOT NULL");

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.VehicleOwnerships)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.VehicleOwnerships)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Order)
                      .WithOne(o => o.VehicleOwnership)
                      .HasForeignKey<VehicleOwnership>(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Warranty>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaBaoHanh");
                entity.Property(e => e.WarrantyCode).HasColumnName("MaCodeBaoHanh");
                entity.Property(e => e.VehicleOwnershipId).HasColumnName("MaSoHuu");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.StartDate).HasColumnName("NgayBatDau");
                entity.Property(e => e.EndDate).HasColumnName("NgayKetThuc");
                entity.Property(e => e.WarrantyPeriodMonths).HasColumnName("SoThangBaoHanh");
                entity.Property(e => e.Conditions).HasColumnName("DieuKienBaoHanh");
                entity.Property(e => e.Status).HasColumnName("TrangThai");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.WarrantyCode).IsUnique();
                entity.HasIndex(e => e.VehicleOwnershipId).IsUnique();
                entity.HasIndex(e => e.CarId);
                entity.HasIndex(e => e.CustomerId);

                entity.HasOne(e => e.VehicleOwnership)
                      .WithOne(v => v.Warranty)
                      .HasForeignKey<Warranty>(e => e.VehicleOwnershipId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.Warranties)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.Warranties)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<WarrantyRequest>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaYeuCau");
                entity.Property(e => e.RequestCode).HasColumnName("MaCodeYeuCau");
                entity.Property(e => e.WarrantyId).HasColumnName("MaBaoHanh");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.IssueDescription).HasColumnName("MoTaSuCo");
                entity.Property(e => e.VehicleCondition).HasColumnName("TinhTrangXe");
                entity.Property(e => e.PreferredDate).HasColumnName("NgayHenMongMuon");
                entity.Property(e => e.ImageUrl).HasColumnName("DuongDanAnh");
                entity.Property(e => e.AdminNotes).HasColumnName("GhiChuAdmin");
                entity.Property(e => e.RejectReason).HasColumnName("LyDoTuChoi");
                entity.Property(e => e.ResultNotes).HasColumnName("GhiChuKetQua");
                entity.Property(e => e.Status).HasColumnName("TrangThai");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.RequestCode).IsUnique();

                entity.HasOne(e => e.Warranty)
                      .WithMany(w => w.WarrantyRequests)
                      .HasForeignKey(e => e.WarrantyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.WarrantyRequests)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.WarrantyRequests)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<MaintenanceAppointment>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaLichBaoDuong");
                entity.Property(e => e.AppointmentCode).HasColumnName("MaCodeLichHen");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.AppointmentDate).HasColumnName("NgayHen");
                entity.Property(e => e.TimeSlot).HasColumnName("KhungGio");
                entity.Property(e => e.Content).HasColumnName("NoiDung");
                entity.Property(e => e.AdminNotes).HasColumnName("GhiChuAdmin");
                entity.Property(e => e.EstimatedCost).HasColumnName("ChiPhiDuKien").HasColumnType("decimal(18,0)");
                entity.Property(e => e.ActualCost).HasColumnName("ChiPhiThucTe").HasColumnType("decimal(18,0)");
                entity.Property(e => e.CompletedDate).HasColumnName("NgayHoanThanh");
                entity.Property(e => e.Status).HasColumnName("TrangThai");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.AppointmentCode).IsUnique();

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.MaintenanceAppointments)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.MaintenanceAppointments)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<MaintenanceHistory>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("MaLichSu");
                entity.Property(e => e.CustomerId).HasColumnName("MaKhachHang");
                entity.Property(e => e.CarId).HasColumnName("MaXe");
                entity.Property(e => e.AppointmentId).HasColumnName("MaLichBaoDuong");
                entity.Property(e => e.MaintenanceDate).HasColumnName("NgayBaoDuong");
                entity.Property(e => e.Content).HasColumnName("NoiDung");
                entity.Property(e => e.Cost).HasColumnName("ChiPhi").HasColumnType("decimal(18,0)");
                entity.Property(e => e.Notes).HasColumnName("GhiChu");
                entity.Property(e => e.CreatedAt).HasColumnName("NgayTao");
                entity.Property(e => e.UpdatedAt).HasColumnName("NgayCapNhat");

                entity.HasIndex(e => e.AppointmentId)
                      .IsUnique()
                      .HasFilter("[MaLichBaoDuong] IS NOT NULL");

                entity.HasOne(e => e.Customer)
                      .WithMany(c => c.MaintenanceHistories)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Car)
                      .WithMany(c => c.MaintenanceHistories)
                      .HasForeignKey(e => e.CarId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Appointment)
                      .WithOne(a => a.MaintenanceHistory)
                      .HasForeignKey<MaintenanceHistory>(e => e.AppointmentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

