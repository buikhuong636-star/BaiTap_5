using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookManager.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTopics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Author", "Description", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Cuộc sống", "Cho tôi xin một vé đi tuổi thơ" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "TS. Lê Xuân Việt", "Lập trình C", "book3.png", "Lập trình C" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "Bác sĩ Đào Xuân Dũng", "Sức khoẻ sinh sản", "book5.png", "Sức khoẻ sinh sản" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "Hoàng Hải Nguyễn", "Cuộc sống rất giống cuộc đời", "book2.png", "Cuộc sống rất giống cuộc đời" });

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Cuộc sống");

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Lập trình");

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Sức khoẻ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Author", "Description", "Title" },
                values: new object[] { "Nguyễn Văn A", "Sách hướng dẫn lập trình ASP.NET Core MVC từ cơ bản đến nâng cao.", "ASP.NET Core MVC Cơ bản" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "Trần Thị B", "Kiến thức về cơ sở dữ liệu SQL Server.", "book2.png", "SQL Server Toàn tập" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "Lê Văn C", "Sách machine learning.", "book3.png", "Machine Learning với Python" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Author", "Description", "ImageCover", "Title" },
                values: new object[] { "Nguyễn Văn D", "Javascript chuyên sâu.", "book4.png", "JavaScript Nâng cao" });

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Lập trình Web");

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Cơ sở dữ liệu");

            migrationBuilder.UpdateData(
                table: "Topics",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Trí tuệ nhân tạo");
        }
    }
}
