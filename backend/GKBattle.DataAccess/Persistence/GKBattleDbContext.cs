using Microsoft.EntityFrameworkCore;

namespace GKBattle.DataAccess.Persistence;

public sealed class GKBattleDbContext(DbContextOptions<GKBattleDbContext> options) : DbContext(options);
