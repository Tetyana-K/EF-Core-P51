using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentApi.Migrations
{
    /// <inheritdoc />
    public partial class AddStringConversionForEventType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MonthEvents",
                table: "MonthEvents");

            migrationBuilder.RenameTable(
                name: "MonthEvents",
                newName: "Events");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Events",
                newName: "EventTitle");

            migrationBuilder.RenameIndex(
                name: "IX_MonthEvents_Name",
                table: "Events",
                newName: "IX_Events_EventTitle");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 8, 22, 45, 12, 789, DateTimeKind.Local).AddTicks(8011),
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "EventType",
                table: "Events",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2026, 12, 9, 22, 45, 12, 793, DateTimeKind.Local).AddTicks(9465),
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Events",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "100, 1")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "EventTitle",
                table: "Events",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Events",
                table: "Events",
                column: "Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_StartTime_LessThan_EndTime",
                table: "Events",
                sql: "[StartTime] <= [EndTime]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Events",
                table: "Events");

            migrationBuilder.DropCheckConstraint(
                name: "CK_StartTime_LessThan_EndTime",
                table: "Events");

            migrationBuilder.RenameTable(
                name: "Events",
                newName: "MonthEvents");

            migrationBuilder.RenameColumn(
                name: "EventTitle",
                table: "MonthEvents",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_Events_EventTitle",
                table: "MonthEvents",
                newName: "IX_MonthEvents_Name");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "MonthEvents",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2026, 12, 8, 22, 45, 12, 789, DateTimeKind.Local).AddTicks(8011));

            migrationBuilder.AlterColumn<int>(
                name: "EventType",
                table: "MonthEvents",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "MonthEvents",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2026, 12, 9, 22, 45, 12, 793, DateTimeKind.Local).AddTicks(9465));

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "MonthEvents",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1")
                .OldAnnotation("SqlServer:Identity", "100, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MonthEvents",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MonthEvents",
                table: "MonthEvents",
                column: "Id");
        }
    }
}
