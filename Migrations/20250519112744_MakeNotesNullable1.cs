using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RailwayDepot.Migrations
{
    /// <inheritdoc />
    public partial class MakeNotesNullable1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wagons_Tracks_TrackNumber",
                table: "Wagons");

            migrationBuilder.DropIndex(
                name: "IX_Wagons_TrackNumber",
                table: "Wagons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tracks",
                table: "Tracks");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Tracks");

            migrationBuilder.RenameColumn(
                name: "CompletionTime",
                table: "Wagons",
                newName: "RemovalTime");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Product",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Wagons",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<DateTime>(
                name: "MemoTime",
                table: "Wagons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NotificationTime",
                table: "Wagons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TrackId",
                table: "Wagons",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Tracks",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tracks",
                table: "Tracks",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TrackId",
                table: "Wagons",
                column: "TrackId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wagons_Tracks_TrackId",
                table: "Wagons",
                column: "TrackId",
                principalTable: "Tracks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wagons_Tracks_TrackId",
                table: "Wagons");

            migrationBuilder.DropIndex(
                name: "IX_Wagons_TrackId",
                table: "Wagons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tracks",
                table: "Tracks");

            migrationBuilder.DropColumn(
                name: "MemoTime",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "NotificationTime",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "TrackId",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Tracks");

            migrationBuilder.RenameColumn(
                name: "RemovalTime",
                table: "Wagons",
                newName: "CompletionTime");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Wagons",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Wagons",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Product",
                table: "Wagons",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Number",
                table: "Wagons",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Wagons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Wagons",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Tracks",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tracks",
                table: "Tracks",
                column: "Number");

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TrackNumber",
                table: "Wagons",
                column: "TrackNumber");

            migrationBuilder.AddForeignKey(
                name: "FK_Wagons_Tracks_TrackNumber",
                table: "Wagons",
                column: "TrackNumber",
                principalTable: "Tracks",
                principalColumn: "Number",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
