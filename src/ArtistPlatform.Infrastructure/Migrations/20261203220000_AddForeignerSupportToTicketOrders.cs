using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtistPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignerSupportToTicketOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Estrangeiros: CPF opcional (manter NOT NULL mas aceitar string vazia)
            // BuyerPhone: aumentar para caber DDI + número (ex.: "14155551234")
            migrationBuilder.AlterColumn<string>(name: "BuyerPhone", table: "TicketOrders",
                type: "character varying(20)", maxLength: 20, nullable: false,
                oldClrType: typeof(string), oldType: "character varying(11)", oldMaxLength: 11);

            migrationBuilder.AddColumn<bool>(name: "IsForeigner", table: "TicketOrders",
                type: "boolean", nullable: false, defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "IsForeigner", table: "TicketOrders");

            migrationBuilder.AlterColumn<string>(name: "BuyerPhone", table: "TicketOrders",
                type: "character varying(11)", maxLength: 11, nullable: false,
                oldClrType: typeof(string), oldType: "character varying(20)", oldMaxLength: 20);
        }
    }
}
