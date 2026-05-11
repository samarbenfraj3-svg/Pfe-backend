using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace STB_API.Migrations
{
    /// <inheritdoc />
    public partial class AddOperationCarte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "systemeai",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    categorie = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ordre = table.Column<int>(type: "int", nullable: false),
                    question_texte = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    champ_cible = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_systemeai", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    Cin = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Prenom = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Datenaissance = table.Column<DateTime>(name: "Date naissance", type: "datetime(6)", nullable: false),
                    Adresse = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telephone = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Mdp = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.Cin);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "compte_bancaire",
                columns: table => new
                {
                    Numero_compte = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RIB = table.Column<int>(type: "int", nullable: false),
                    Solde = table.Column<float>(type: "float", nullable: false),
                    Retrait_bloque = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Plafond = table.Column<float>(type: "float", nullable: false),
                    Cin_user = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compte_bancaire", x => x.Numero_compte);
                    table.ForeignKey(
                        name: "FK_compte_bancaire_user_Cin_user",
                        column: x => x.Cin_user,
                        principalTable: "user",
                        principalColumn: "Cin");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "reclamation",
                columns: table => new
                {
                    id_reclamation = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    sujet = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    description = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    date_soumission = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    statut_reclamation = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    reponseAI = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    traiterAI = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    transferAgence = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Cin_user = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reclamation", x => x.id_reclamation);
                    table.ForeignKey(
                        name: "FK_reclamation_user_Cin_user",
                        column: x => x.Cin_user,
                        principalTable: "user",
                        principalColumn: "Cin",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "carte_bancaire",
                columns: table => new
                {
                    numero_carte = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    plafond_mensuel = table.Column<float>(type: "float", nullable: false),
                    nom_titulaire = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    code = table.Column<int>(type: "int", nullable: false),
                    Numero_compte = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_carte_bancaire", x => x.numero_carte);
                    table.ForeignKey(
                        name: "FK_carte_bancaire_compte_bancaire_Numero_compte",
                        column: x => x.Numero_compte,
                        principalTable: "compte_bancaire",
                        principalColumn: "Numero_compte",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "facture",
                columns: table => new
                {
                    codeBarre = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    montant = table.Column<float>(type: "float", nullable: false),
                    founisseur = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Numero_compte = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_facture", x => x.codeBarre);
                    table.ForeignKey(
                        name: "FK_facture_compte_bancaire_Numero_compte",
                        column: x => x.Numero_compte,
                        principalTable: "compte_bancaire",
                        principalColumn: "Numero_compte",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transaction",
                columns: table => new
                {
                    Id_transaction = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Typetransaction = table.Column<string>(name: "Type transaction", type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Montant = table.Column<float>(type: "float", nullable: false),
                    Datetransaction = table.Column<DateTime>(name: "Date transaction", type: "datetime(6)", nullable: false),
                    Beneficiaire = table.Column<int>(type: "int", nullable: false),
                    Numero_compte = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transaction", x => x.Id_transaction);
                    table.ForeignKey(
                        name: "FK_transaction_compte_bancaire_Numero_compte",
                        column: x => x.Numero_compte,
                        principalTable: "compte_bancaire",
                        principalColumn: "Numero_compte",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OperationCartes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    NumeroCarte = table.Column<int>(type: "int", nullable: false),
                    TypeOperation = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DateOperation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Statut = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OperationCartes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OperationCartes_carte_bancaire_NumeroCarte",
                        column: x => x.NumeroCarte,
                        principalTable: "carte_bancaire",
                        principalColumn: "numero_carte",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "transferflash",
                columns: table => new
                {
                    id_transfer = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    mode_transfer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    qrCode = table.Column<int>(type: "int", nullable: false),
                    RIB_beneficier = table.Column<int>(type: "int", nullable: false),
                    montant = table.Column<float>(type: "float", nullable: false),
                    faceIDValide = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Id_transaction = table.Column<int>(type: "int", nullable: true),
                    nom_beneficier = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transferflash", x => x.id_transfer);
                    table.ForeignKey(
                        name: "FK_transferflash_transaction_Id_transaction",
                        column: x => x.Id_transaction,
                        principalTable: "transaction",
                        principalColumn: "Id_transaction");
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_carte_bancaire_Numero_compte",
                table: "carte_bancaire",
                column: "Numero_compte");

            migrationBuilder.CreateIndex(
                name: "IX_compte_bancaire_Cin_user",
                table: "compte_bancaire",
                column: "Cin_user",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_facture_Numero_compte",
                table: "facture",
                column: "Numero_compte");

            migrationBuilder.CreateIndex(
                name: "IX_OperationCartes_NumeroCarte",
                table: "OperationCartes",
                column: "NumeroCarte");

            migrationBuilder.CreateIndex(
                name: "IX_reclamation_Cin_user",
                table: "reclamation",
                column: "Cin_user");

            migrationBuilder.CreateIndex(
                name: "IX_transaction_Numero_compte",
                table: "transaction",
                column: "Numero_compte");

            migrationBuilder.CreateIndex(
                name: "IX_transferflash_Id_transaction",
                table: "transferflash",
                column: "Id_transaction",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "facture");

            migrationBuilder.DropTable(
                name: "OperationCartes");

            migrationBuilder.DropTable(
                name: "reclamation");

            migrationBuilder.DropTable(
                name: "systemeai");

            migrationBuilder.DropTable(
                name: "transferflash");

            migrationBuilder.DropTable(
                name: "carte_bancaire");

            migrationBuilder.DropTable(
                name: "transaction");

            migrationBuilder.DropTable(
                name: "compte_bancaire");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
