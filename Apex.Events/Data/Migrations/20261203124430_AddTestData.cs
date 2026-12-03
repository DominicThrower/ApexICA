using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Apex.Events.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTestData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Date", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual Gala" },
                    { 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Charity Auction" },
                    { 3, new DateTime(2027, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate Retreat" },
                    { 4, new DateTime(2027, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Product Launch" },
                    { 5, new DateTime(2027, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wedding Reception" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "GuestId", "Name" },
                values: new object[,]
                {
                    { 1, "Alice Johnson" },
                    { 2, "Bob Smith" },
                    { 3, "Charlie Brown" },
                    { 4, "Diana Wilson" },
                    { 5, "Eve Davis" },
                    { 6, "Frank Miller" },
                    { 7, "Grace Lee" },
                    { 8, "Henry Clark" },
                    { 9, "Isabella Lewis" },
                    { 10, "Jack Walker" },
                    { 11, "Karen Hall" },
                    { 12, "Liam Allen" },
                    { 13, "Mia Young" },
                    { 14, "Noah King" },
                    { 15, "Olivia Scott" }
                });

            migrationBuilder.InsertData(
                table: "Staff",
                columns: new[] { "StaffId", "FullName", "Role" },
                values: new object[,]
                {
                    { 1, "John Doe", "Event Manager" },
                    { 2, "Jane Smith", "Lead Chef" },
                    { 3, "Michael Johnson", "Waiter" },
                    { 4, "Emily Davis", "Waiter" },
                    { 5, "David Wilson", "Chef" },
                    { 6, "Sarah Brown", "Bartender" },
                    { 7, "James Taylor", "Security" },
                    { 8, "Olivia Martinez", "Photographer" },
                    { 9, "William Anderson", "DJ" },
                    { 10, "Sophia Thomas", "Event Coordinator" }
                });

            migrationBuilder.InsertData(
                table: "Staffings",
                columns: new[] { "StaffingId", "AssignedRole", "EventId", "StaffId" },
                values: new object[,]
                {
                    { 1, "Event Manager", 1, 1 },
                    { 2, "Security", 1, 2 },
                    { 3, "Photographer", 1, 3 },
                    { 4, "Event Manager", 2, 1 },
                    { 5, "Security", 2, 4 },
                    { 6, "Event Coordinator", 2, 5 },
                    { 7, "Photographer", 3, 3 },
                    { 8, "Security", 3, 7 },
                    { 9, "Event Manager", 3, 6 },
                    { 10, "Security", 4, 2 },
                    { 11, "Event Coordinator", 4, 5 },
                    { 12, "Photographer", 4, 8 },
                    { 13, "Event Manager", 4, 9 },
                    { 14, "Security", 5, 10 },
                    { 15, "Event Manager", 5, 1 },
                    { 16, "Photographer", 5, 3 },
                    { 17, "Event Coordinator", 5, 4 },
                    { 18, "Security", 5, 7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "GuestId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Staffings",
                keyColumn: "StaffingId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "EventId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Staff",
                keyColumn: "StaffId",
                keyValue: 10);
        }
    }
}
