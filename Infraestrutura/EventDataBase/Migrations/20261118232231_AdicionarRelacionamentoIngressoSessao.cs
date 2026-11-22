using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infraestrutura.EventDataBase.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarRelacionamentoIngressoSessao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Idingresso",
                table: "Pagamentos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "IngressoIdIngresso",
                table: "Pagamentos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "IdSessao",
                table: "Ingressos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "EventoIdEvento",
                table: "Eventos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_IngressoIdIngresso",
                table: "Pagamentos",
                column: "IngressoIdIngresso");

            migrationBuilder.CreateIndex(
                name: "IX_Ingressos_IdSessao",
                table: "Ingressos",
                column: "IdSessao");

            migrationBuilder.CreateIndex(
                name: "IX_Eventos_EventoIdEvento",
                table: "Eventos",
                column: "EventoIdEvento");

            migrationBuilder.AddForeignKey(
                name: "FK_Eventos_Eventos_EventoIdEvento",
                table: "Eventos",
                column: "EventoIdEvento",
                principalTable: "Eventos",
                principalColumn: "IdEvento");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingressos_Sessoes_IdSessao",
                table: "Ingressos",
                column: "IdSessao",
                principalTable: "Sessoes",
                principalColumn: "IdSessao",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagamentos_Ingressos_IngressoIdIngresso",
                table: "Pagamentos",
                column: "IngressoIdIngresso",
                principalTable: "Ingressos",
                principalColumn: "IdIngresso",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Eventos_Eventos_EventoIdEvento",
                table: "Eventos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ingressos_Sessoes_IdSessao",
                table: "Ingressos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagamentos_Ingressos_IngressoIdIngresso",
                table: "Pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_Pagamentos_IngressoIdIngresso",
                table: "Pagamentos");

            migrationBuilder.DropIndex(
                name: "IX_Ingressos_IdSessao",
                table: "Ingressos");

            migrationBuilder.DropIndex(
                name: "IX_Eventos_EventoIdEvento",
                table: "Eventos");

            migrationBuilder.DropColumn(
                name: "Idingresso",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "IngressoIdIngresso",
                table: "Pagamentos");

            migrationBuilder.DropColumn(
                name: "IdSessao",
                table: "Ingressos");

            migrationBuilder.DropColumn(
                name: "EventoIdEvento",
                table: "Eventos");
        }
    }
}
