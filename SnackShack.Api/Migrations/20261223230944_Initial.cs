using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SnackShack.Api.Migrations;

/// <inheritdoc />
public partial class _20261223230944_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "admin_roles",
            columns: table => new
            {
                Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                FullAccess = table.Column<bool>(type: "boolean", nullable: false),
                Permissions = table.Column<List<string>>(type: "text[]", nullable: false),
                BuiltIn = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin_roles", x => x.Name);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "email_rules",
            columns: table => new
            {
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Note = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                SkipVerification = table.Column<bool>(type: "boolean", nullable: false),
                Disabled = table.Column<bool>(type: "boolean", nullable: false),
                AdminRoles = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                AddedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                AddedBy = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_email_rules", x => x.NormalizedEmail);
            });

        migrationBuilder.CreateTable(
            name: "error_reports",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Message = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                Detail = table.Column<string>(type: "text", nullable: false),
                Where = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                FirstSeen = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastSeen = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Count = table.Column<int>(type: "integer", nullable: false),
                UserIds = table.Column<string>(type: "jsonb", nullable: false),
                LatestVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                StatusChangedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Regressed = table.Column<bool>(type: "boolean", nullable: false),
                Note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_error_reports", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "finance_entries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Category = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                Amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                Repeat = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                Note = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                CreatedBy = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_finance_entries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "mail_accounts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Address = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                Username = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                EncryptedPassword = table.Column<byte[]>(type: "bytea", nullable: false),
                ImapHost = table.Column<string>(type: "character varying(253)", maxLength: 253, nullable: false),
                ImapPort = table.Column<int>(type: "integer", nullable: false),
                SmtpHost = table.Column<string>(type: "character varying(253)", maxLength: 253, nullable: false),
                SmtpPort = table.Column<int>(type: "integer", nullable: false),
                SaveSentCopy = table.Column<bool>(type: "boolean", nullable: false),
                Signature = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                CreatedBy = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_mail_accounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "server_errors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                At = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Method = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Path = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                Type = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Message = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                Detail = table.Column<string>(type: "text", nullable: false),
                TraceId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Source = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ReportId = table.Column<Guid>(type: "uuid", nullable: true),
                AppVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Device = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_server_errors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "server_settings",
            columns: table => new
            {
                Key = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Value = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_server_settings", x => x.Key);
            });

        migrationBuilder.CreateTable(
            name: "ad_rewards",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                Kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Amount = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                GrantedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                TransactionId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ad_rewards", x => x.Id);
                table.ForeignKey(
                    name: "FK_ad_rewards_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "admin_user_roles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                RoleName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_admin_user_roles", x => new { x.UserId, x.RoleName });
                table.ForeignKey(
                    name: "FK_admin_user_roles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_admin_user_roles_admin_roles_RoleName",
                    column: x => x.RoleName,
                    principalTable: "admin_roles",
                    principalColumn: "Name",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<string>(type: "text", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "player_grants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                Source = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Cash = table.Column<int>(type: "integer", nullable: false),
                Sugar = table.Column<int>(type: "integer", nullable: false),
                Note = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                At = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_player_grants", x => x.Id);
                table.ForeignKey(
                    name: "FK_player_grants_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "player_ops",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                OpId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Kind = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Target = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Amount = table.Column<int>(type: "integer", nullable: false),
                At = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ReceivedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Error = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_player_ops", x => new { x.UserId, x.OpId });
                table.ForeignKey(
                    name: "FK_player_ops_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "players",
            columns: table => new
            {
                UserId = table.Column<string>(type: "text", nullable: false),
                State = table.Column<string>(type: "jsonb", nullable: false),
                Cash = table.Column<int>(type: "integer", nullable: false),
                Unlocked = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastOpAt = table.Column<long>(type: "bigint", nullable: false),
                Platform = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                AppVersion = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_players", x => x.UserId);
                table.ForeignKey(
                    name: "FK_players_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "refresh_tokens",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: false),
                TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                FamilyId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_refresh_tokens", x => x.Id);
                table.ForeignKey(
                    name: "FK_refresh_tokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "store_purchases",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<string>(type: "text", nullable: true),
                Store = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                TransactionId = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                OrderId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                ProductId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Cash = table.Column<int>(type: "integer", nullable: false),
                Test = table.Column<bool>(type: "boolean", nullable: false),
                At = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                RefundedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_store_purchases", x => x.Id);
                table.ForeignKey(
                    name: "FK_store_purchases_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ad_rewards_TransactionId",
            table: "ad_rewards",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ad_rewards_UserId_GrantedAt",
            table: "ad_rewards",
            columns: new[] { "UserId", "GrantedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_admin_user_roles_RoleName",
            table: "admin_user_roles",
            column: "RoleName");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_error_reports_Fingerprint",
            table: "error_reports",
            column: "Fingerprint",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_error_reports_Status_LastSeen",
            table: "error_reports",
            columns: new[] { "Status", "LastSeen" });

        migrationBuilder.CreateIndex(
            name: "IX_finance_entries_StartDate",
            table: "finance_entries",
            column: "StartDate");

        migrationBuilder.CreateIndex(
            name: "IX_mail_accounts_Address",
            table: "mail_accounts",
            column: "Address",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_player_grants_UserId_At",
            table: "player_grants",
            columns: new[] { "UserId", "At" });

        migrationBuilder.CreateIndex(
            name: "IX_player_ops_Kind_ReceivedAt",
            table: "player_ops",
            columns: new[] { "Kind", "ReceivedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_player_ops_UserId_ReceivedAt",
            table: "player_ops",
            columns: new[] { "UserId", "ReceivedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_players_UpdatedAt",
            table: "players",
            column: "UpdatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_refresh_tokens_FamilyId",
            table: "refresh_tokens",
            column: "FamilyId");

        migrationBuilder.CreateIndex(
            name: "IX_refresh_tokens_TokenHash",
            table: "refresh_tokens",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_refresh_tokens_UserId",
            table: "refresh_tokens",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_server_errors_At",
            table: "server_errors",
            column: "At");

        migrationBuilder.CreateIndex(
            name: "IX_server_errors_ReportId",
            table: "server_errors",
            column: "ReportId");

        migrationBuilder.CreateIndex(
            name: "IX_store_purchases_At",
            table: "store_purchases",
            column: "At");

        migrationBuilder.CreateIndex(
            name: "IX_store_purchases_Store_TransactionId",
            table: "store_purchases",
            columns: new[] { "Store", "TransactionId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_store_purchases_UserId",
            table: "store_purchases",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ad_rewards");

        migrationBuilder.DropTable(
            name: "admin_user_roles");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "email_rules");

        migrationBuilder.DropTable(
            name: "error_reports");

        migrationBuilder.DropTable(
            name: "finance_entries");

        migrationBuilder.DropTable(
            name: "mail_accounts");

        migrationBuilder.DropTable(
            name: "player_grants");

        migrationBuilder.DropTable(
            name: "player_ops");

        migrationBuilder.DropTable(
            name: "players");

        migrationBuilder.DropTable(
            name: "refresh_tokens");

        migrationBuilder.DropTable(
            name: "server_errors");

        migrationBuilder.DropTable(
            name: "server_settings");

        migrationBuilder.DropTable(
            name: "store_purchases");

        migrationBuilder.DropTable(
            name: "admin_roles");

        migrationBuilder.DropTable(
            name: "AspNetUsers");
    }
}
