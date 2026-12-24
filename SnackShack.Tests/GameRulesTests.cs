using SnackShack.Shared;

namespace SnackShack.Tests;

public class GameRulesTests
{
    const long T0 = 1_800_000_000;
    readonly GameConfig config = new();
    readonly PlayerState state;

    public GameRulesTests() => state = GameRules.New(config, T0);

    string? Do(string kind, long at, int amount = 0, string target = "", params string[] loot) =>
        GameRules.Apply(state, new GameOp { Id = Guid.NewGuid().ToString(), Kind = kind, Amount = amount, Target = target, Loot = [.. loot] }, config, at);

    [Fact]
    public void Catalog_ids_are_unique_and_stealable_things_exist_somewhere()
    {
        Assert.Equal(60, Catalog.Missions.Length);
        Assert.Equal(Catalog.Pieces.Length, Catalog.Pieces.Select(p => p.Id).Distinct().Count());
        foreach (var piece in Catalog.Pieces)
        {
            Assert.True(piece.Price > 0 != piece.FoundIn.Length > 0, piece.Id + " is either sold or stolen");
            if (piece.FoundIn.Length > 0) Assert.Contains(Catalog.Missions, m => m.Scene == piece.FoundIn);
        }
    }

    [Fact]
    public void A_clean_getaway_pays_opens_the_next_job_and_gives_the_sugar_back()
    {
        Assert.Null(Do(OpKinds.Start, T0));
        Assert.Equal(4, state.Sugar);
        Assert.Null(Do(OpKinds.Pass, T0 + 60));
        Assert.Equal((70, 2, 5), (state.Cash, state.Unlocked, state.Sugar));
    }

    [Fact]
    public void A_job_cannot_be_passed_twice_unstarted_locked_or_too_fast()
    {
        Assert.NotNull(Do(OpKinds.Pass, T0));
        Assert.NotNull(Do(OpKinds.Start, T0, 1));
        Assert.NotNull(Do(OpKinds.Start, T0, -1));
        Do(OpKinds.Start, T0);
        Assert.NotNull(Do(OpKinds.Pass, T0 + 1));
        Assert.Null(Do(OpKinds.Pass, T0 + 60));
        Assert.NotNull(Do(OpKinds.Pass, T0 + 120));
        Assert.Equal(70, state.Cash);
    }

    [Fact]
    public void Sugar_runs_out_and_comes_back_with_time()
    {
        for (int i = 0; i < 5; i++) Assert.Null(Do(OpKinds.Start, T0 + i));
        Assert.Equal("Out of sugar.", Do(OpKinds.Start, T0 + 10));
        Assert.Equal(480 - 10, GameRules.Wait(state, config, T0 + 10));
        Assert.Null(Do(OpKinds.Start, T0 + 480));
        GameRules.Refill(state, config, T0 + 480 * 100);
        Assert.Equal(5, state.Sugar);
        Assert.Equal(0, GameRules.Wait(state, config, T0 + 480 * 100));
    }

    [Fact]
    public void Setting_the_clock_back_neither_locks_out_nor_pays()
    {
        Do(OpKinds.Start, T0);
        GameRules.Refill(state, config, T0 - 100000);
        Assert.Equal(4, state.Sugar);
        Assert.InRange(GameRules.Wait(state, config, T0 - 100000), 1, 480);
    }

    [Fact]
    public void Extra_sugar_from_ads_is_kept_above_the_usual_most()
    {
        GameRules.Give(state, 0, 3);
        GameRules.Refill(state, config, T0 + 100000);
        Assert.Equal(8, state.Sugar);
    }

    [Fact]
    public void Buying_needs_the_cash_and_happens_once()
    {
        Assert.Equal("Not enough cash.", Do(OpKinds.Buy, T0, target: "hat_top"));
        Assert.Null(Do(OpKinds.Buy, T0, target: "shoes"));
        Assert.Equal(10, state.Cash);
        GameRules.Give(state, 1000, 0);
        Assert.NotNull(Do(OpKinds.Buy, T0, target: "shoes"));
        Assert.NotNull(Do(OpKinds.Buy, T0, target: "hat_crown"));
        Assert.NotNull(Do(OpKinds.Buy, T0, target: "nonsense"));
        config.Prices["hat_top"] = 10;
        Assert.Null(Do(OpKinds.Buy, T0, target: "hat_top"));
        Assert.Equal(1000, state.Cash);
    }

    [Fact]
    public void One_cosmetic_per_slot_and_two_pieces_of_gear()
    {
        state.Owned.AddRange(["shoes", "runner", "gloves", "hat_cap", "hat_top", "face_mask"]);
        Assert.Null(Do(OpKinds.Wear, T0, target: "shoes"));
        Assert.Null(Do(OpKinds.Wear, T0, target: "runner"));
        Assert.NotNull(Do(OpKinds.Wear, T0, target: "gloves"));
        Assert.Null(Do(OpKinds.Wear, T0, target: "hat_cap"));
        Assert.Null(Do(OpKinds.Wear, T0, target: "face_mask"));
        Assert.Null(Do(OpKinds.Wear, T0, target: "hat_top"));
        Assert.Equal(["shoes", "runner", "face_mask", "hat_top"], state.Worn);
        Assert.NotNull(Do(OpKinds.Wear, T0, target: "hat_crown"));
        Do(OpKinds.TakeOff, T0, target: "shoes");
        Assert.Null(Do(OpKinds.Wear, T0, target: "gloves"));
    }

    [Fact]
    public void Only_a_jobs_own_cosmetic_can_be_carried_out_of_it()
    {
        Do(OpKinds.Start, T0);
        Do(OpKinds.Pass, T0 + 60, loot: ["hat_straw", "hat_crown", "hat_top", "x"]);
        Assert.Equal(["hat_straw"], state.Owned);
    }

    [Fact]
    public void Old_progress_comes_in_once_within_limits()
    {
        var old = new PlayerState { Cash = 9_999_999, Unlocked = 900, ArcadeBest = 12, Owned = ["shoes", "hat_crown"], Worn = ["shoes", "hat_crown"] };
        Assert.Null(GameRules.Apply(state, new GameOp { Kind = OpKinds.Import, Old = old }, config, T0));
        Assert.Equal((20000, Catalog.Missions.Length, 12), (state.Cash, state.Unlocked, state.ArcadeBest));
        Assert.Equal(["shoes"], state.Owned);
        Assert.Equal(["shoes"], state.Worn);
        Assert.NotNull(GameRules.Apply(state, new GameOp { Kind = OpKinds.Import, Old = old }, config, T0));
    }

    [Fact]
    public void The_same_steps_give_the_same_result_on_game_and_server()
    {
        var server = state.Clone();
        var ops = new (string Kind, int Amount, string Target, long At)[]
        {
            (OpKinds.Start, 0, "", T0), (OpKinds.Pass, 0, "", T0 + 50), (OpKinds.Buy, 0, "shoes", T0 + 60),
            (OpKinds.Wear, 0, "shoes", T0 + 61), (OpKinds.Start, 1, "", T0 + 70), (OpKinds.Arcade, 33, "", T0 + 900)
        };
        foreach (var target in new[] { state, server })
            foreach (var op in ops)
                Assert.Null(GameRules.Apply(target, new GameOp { Kind = op.Kind, Amount = op.Amount, Target = op.Target }, config, op.At));
        Assert.Equal(System.Text.Json.JsonSerializer.Serialize(state), System.Text.Json.JsonSerializer.Serialize(server));
    }

    [Fact]
    public void A_bribe_costs_cash_but_never_more_than_there_is()
    {
        Assert.Null(Do(OpKinds.Spend, T0, 20));
        Assert.Equal(30, state.Cash);
        Assert.NotNull(Do(OpKinds.Spend, T0, 31));
        Assert.NotNull(Do(OpKinds.Spend, T0, -5));
        Assert.Equal(30, state.Cash);
    }
}
