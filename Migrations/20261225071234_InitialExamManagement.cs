using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BaiKiemTra.Migrations
{
    /// <inheritdoc />
    public partial class InitialExamManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien");

            migrationBuilder.DropColumn(
                name: "Diem",
                table: "SinhVien");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "SinhVien",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0)
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "SinhVien",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Khoa",
                table: "SinhVien",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgaySinh",
                table: "SinhVien",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "KyThiChuanDauRa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MaKyThi = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TenKyThi = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    NgayThi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DiemDat = table.Column<double>(type: "REAL", nullable: false, defaultValue: 5.0),
                    LoaiChungChi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KyThiChuanDauRa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaThi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SinhVienId = table.Column<int>(type: "INTEGER", nullable: false),
                    KyThiId = table.Column<int>(type: "INTEGER", nullable: false),
                    DiemLyThuyet = table.Column<double>(type: "REAL", precision: 4, scale: 2, nullable: false),
                    DiemThucHanh = table.Column<double>(type: "REAL", precision: 4, scale: 2, nullable: false),
                    DiemTongKet = table.Column<double>(type: "REAL", precision: 4, scale: 2, nullable: false),
                    TrangThaiDat = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    SoChungChi = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    GhiChu = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaThi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KetQuaThi_KyThiChuanDauRa_KyThiId",
                        column: x => x.KyThiId,
                        principalTable: "KyThiChuanDauRa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KetQuaThi_SinhVien_SinhVienId",
                        column: x => x.SinhVienId,
                        principalTable: "SinhVien",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SinhVien_MaSV",
                table: "SinhVien",
                column: "MaSV",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaThi_KyThiId",
                table: "KetQuaThi",
                column: "KyThiId");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaThi_SinhVienId_KyThiId",
                table: "KetQuaThi",
                columns: new[] { "SinhVienId", "KyThiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KyThiChuanDauRa_MaKyThi",
                table: "KyThiChuanDauRa",
                column: "MaKyThi",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQuaThi");

            migrationBuilder.DropTable(
                name: "KyThiChuanDauRa");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien");

            migrationBuilder.DropIndex(
                name: "IX_SinhVien_MaSV",
                table: "SinhVien");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "SinhVien");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "SinhVien");

            migrationBuilder.DropColumn(
                name: "Khoa",
                table: "SinhVien");

            migrationBuilder.DropColumn(
                name: "NgaySinh",
                table: "SinhVien");

            migrationBuilder.AddColumn<double>(
                name: "Diem",
                table: "SinhVien",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien",
                column: "MaSV");
        }
    }
}
