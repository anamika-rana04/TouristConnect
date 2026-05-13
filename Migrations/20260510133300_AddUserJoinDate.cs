using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristConnect.Migrations
{
    /// <inheritdoc />
    public partial class AddUserJoinDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "JoinDate",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "An iconic 450-feet long suspension bridge across the Ganges. It is a legendary landmark believed to be where Lord Lakshman crossed the river on jute ropes, offering breathtaking views of the Himalayas.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Also known as Chaurasi Kutia, this historic site is where the Beatles studied meditation in 1968. Now a beautiful ruin within a national park, it features vibrant murals and a serene atmosphere.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "The most sacred bathing spot in Rishikesh where three holy rivers meet. It is famous for the mesmerizing evening 'Ganga Aarti' ceremony filled with oil lamps, chants, and spiritual energy.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JoinDate",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Lakshman Jhula is an iconic suspension bridge across the river Ganges, located 5 kilometers north-east of the city of Rishikesh in the Indian state of Uttarakhand. The bridge connects the two villages of Tapovan in Tehri Garhwal district and Jonk in Pauri Garhwal district. It is a legendary landmark where it is believed that Lord Lakshman crossed the Ganges on jute ropes. The bridge offers stunning views of the river and the surrounding temples.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Also known as Chaurasi Kutia, the Beatles Ashram is a spiritual site where the Beatles stayed in 1968 to study transcendental meditation with Maharishi Mahesh Yogi. Located within the Rajaji National Park, the ashram is now a beautiful ruin covered in vibrant graffiti and murals. It is a peaceful sanctuary for yoga enthusiasts, music lovers, and history buffs seeking a glimpse into the spiritual journey of the Fab Four.");

            migrationBuilder.UpdateData(
                table: "Places",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Triveni Ghat is the most famous and holy bathing ghat in Rishikesh, situated on the banks of the Ganges. It is the confluence of three sacred rivers—the Ganga, the Yamuna, and the Saraswati. Every evening, the 'Ganga Aarti' (ritual of fire) is performed here, creating a magical atmosphere with hundreds of oil lamps floating on the river and the sound of bells and chants echoing through the air. It's a deeply spiritual experience for visitors.");
        }
    }
}
