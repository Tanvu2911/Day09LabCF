using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VvtDay09LabCF.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VvtLoai_San_Pham",
                columns: table => new
                {
                    vvtId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    vvtMaLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    vvtTenLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    vvtTrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VvtLoai_San_Pham", x => x.vvtId);
                });

            migrationBuilder.CreateTable(
                name: "VvtSan_Pham",
                columns: table => new
                {
                    vvtId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    vvtMaSanPham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vvtTenSanPham = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vvtHinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    vvtSoLuong = table.Column<int>(type: "int", nullable: false),
                    vvtDonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    vvtLoaiSanPham = table.Column<long>(type: "bigint", nullable: false),
                    VvtLoai_San_PhamvvtId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VvtSan_Pham", x => x.vvtId);
                    table.ForeignKey(
                        name: "FK_VvtSan_Pham_VvtLoai_San_Pham_VvtLoai_San_PhamvvtId",
                        column: x => x.VvtLoai_San_PhamvvtId,
                        principalTable: "VvtLoai_San_Pham",
                        principalColumn: "vvtId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VvtSan_Pham_VvtLoai_San_PhamvvtId",
                table: "VvtSan_Pham",
                column: "VvtLoai_San_PhamvvtId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VvtSan_Pham");

            migrationBuilder.DropTable(
                name: "VvtLoai_San_Pham");
        }
    }
}
