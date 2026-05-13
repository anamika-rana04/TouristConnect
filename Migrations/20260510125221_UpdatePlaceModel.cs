using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristConnect.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePlaceModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Places",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MapUrl",
                table: "Places",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageUrl", "MapUrl" },
                values: new object[] { "Lakshman Jhula is an iconic suspension bridge across the river Ganges, located 5 kilometers north-east of the city of Rishikesh in the Indian state of Uttarakhand. The bridge connects the two villages of Tapovan in Tehri Garhwal district and Jonk in Pauri Garhwal district. It is a legendary landmark where it is believed that Lord Lakshman crossed the Ganges on jute ropes. The bridge offers stunning views of the river and the surrounding temples.", "https://images.unsplash.com/photo-1590050752117-23a4d75e1e96?auto=format&fit=crop&q=80&w=800", "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.123456789!2d78.3283!3d30.1306!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3909166f40000001%3A0x6b907578278f237f!2sLakshman%20Jhula!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin" });

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageUrl", "MapUrl" },
                values: new object[] { "Also known as Chaurasi Kutia, the Beatles Ashram is a spiritual site where the Beatles stayed in 1968 to study transcendental meditation with Maharishi Mahesh Yogi. Located within the Rajaji National Park, the ashram is now a beautiful ruin covered in vibrant graffiti and murals. It is a peaceful sanctuary for yoga enthusiasts, music lovers, and history buffs seeking a glimpse into the spiritual journey of the Fab Four.", "https://images.unsplash.com/photo-1544735716-392fe2489ffa?auto=format&fit=crop&q=80&w=800", "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.5!2d78.31!3d30.11!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x390916365f583557%3A0x539c394c26425091!2sThe%20Beatles%20Ashram!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin" });

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageUrl", "MapUrl" },
                values: new object[] { "Triveni Ghat is the most famous and holy bathing ghat in Rishikesh, situated on the banks of the Ganges. It is the confluence of three sacred rivers—the Ganga, the Yamuna, and the Saraswati. Every evening, the 'Ganga Aarti' (ritual of fire) is performed here, creating a magical atmosphere with hundreds of oil lamps floating on the river and the sound of bells and chants echoing through the air. It's a deeply spiritual experience for visitors.", "https://images.unsplash.com/photo-1561361058-c24cecae35ca?auto=format&fit=crop&q=80&w=800", "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3448.8!2d78.29!3d30.10!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x39091617e47f717d%3A0xc3c6f49633e2b7e5!2sTriveni%20Ghat!5e0!3m2!1sen!2sin!4v1620000000000!5m2!1sen!2sin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "MapUrl",
                table: "Places");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "A famous hanging bridge across the Ganges.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "A spiritual site where the Beatles stayed in 1968.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "A holy ghat for evening Ganga Aarti.");
        }
    }
}
