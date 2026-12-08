using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace MiniHttpServer.Repositories;

public sealed class CardRepository
{
    private readonly IOrmContext _orm;

    public CardRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _orm = new OrmContext(connectionString);
    }
    public async Task<IReadOnlyList<int>> SearchIdsAsync(
    string q,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id AS "Id"
            FROM cards
            WHERE name ILIKE @q
               OR description ILIKE @q
            ORDER BY tier, name;
            """;

        var rows = await _orm.QueryAsync<CardIdRow>(
            sql,
            new Dictionary<string, object?>
            {
                ["q"] = $"%{q.Trim()}%"
            },
            cancellationToken);

        return rows.Select(row => row.Id).ToList();
    }
    public async Task<IReadOnlyList<CardListItem>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                c.id          AS "Id",
                c.name        AS "Name",
                c.description AS "Description",
                c.attack      AS "Attack",
                c.health      AS "Health",
                c.tier        AS "Tier",
                c.image_path  AS "ImagePath",
                COALESCE(
                    string_agg(t.name, ',' ORDER BY ct.is_primary DESC, t.name),
                    ''
                ) AS "TribeNames"
            FROM cards c
            LEFT JOIN cards_tribes ct ON ct.card_id = c.id
            LEFT JOIN tribes t ON t.id = ct.tribe_id
            GROUP BY
                c.id,
                c.name,
                c.description,
                c.attack,
                c.health,
                c.tier,
                c.image_path
            ORDER BY c.tier, c.name;
            """;
        return await _orm.QueryAsync<CardListItem>(
            sql,
            cancellationToken: cancellationToken);
        
    }

    public async Task<bool> UpdateAsync(
    Card card,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        UPDATE cards
        SET slug = @slug,
            name = @name,
            description = @description,
            attack = @attack,
            health = @health,
            tier = @tier,
            image_path = @imagePath
        WHERE id = @id;
        """;

        int affected = await _orm.ExecuteAsync(
            sql,
            new Dictionary<string, object?>
            {
                ["id"] = card.Id,
                ["slug"] = card.Slug,
                ["name"] = card.Name,
                ["description"] = card.Description,
                ["attack"] = card.Attack,
                ["health"] = card.Health,
                ["tier"] = card.Tier,
                ["imagePath"] = card.ImagePath
            },
            cancellationToken);

        return affected > 0;
    }

    public async Task<bool> DeleteAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        DELETE FROM cards
        WHERE id = @id;

        SELECT setval(
            'public.cards_id_seq',
            (SELECT COALESCE(MAX(id), 1) FROM cards),
            EXISTS (SELECT 1 FROM cards)
        );
        """;

        int affected = await _orm.ExecuteAsync(
            sql,
            new Dictionary<string, object?>
            {
                ["id"] = id
            },
            cancellationToken);

        return affected > 0;
    }
    public async Task<Card?> GetByIdAsync(
    int id,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
            id          AS "Id",
            slug        AS "Slug",
            name        AS "Name",
            description AS "Description",
            attack      AS "Attack",
            health      AS "Health",
            tier        AS "Tier",
            image_path  AS "ImagePath"
        FROM cards
        WHERE id = @id;
        """;

        var rows = await _orm.QueryAsync<Card>(
            sql,
            new Dictionary<string, object?>
            {
                ["id"] = id
            },
            cancellationToken);

        return rows.FirstOrDefault();
    }
    public async Task<IReadOnlyList<TribeOption>> GetTribeOptionsAsync(
    int cardId,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
            t.id   AS "Id",
            t.name AS "Name",
            (ct.card_id IS NOT NULL) AS "Selected"
        FROM tribes t
        LEFT JOIN cards_tribes ct
            ON ct.tribe_id = t.id
           AND ct.card_id = @cardId
        ORDER BY t.id;
        """;

        return await _orm.QueryAsync<TribeOption>(
            sql,
            new Dictionary<string, object?>
            {
                ["cardId"] = cardId
            },
            cancellationToken);
    }

    public async Task<int> InsertAsync(
    Card card,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        INSERT INTO cards
        (
            slug,
            name,
            description,
            attack,
            health,
            tier,
            image_path
        )
        VALUES
        (
            @slug,
            @name,
            @description,
            @attack,
            @health,
            @tier,
            @imagePath
        )
        RETURNING id AS "Id";
        """;

        var rows = await _orm.QueryAsync<CardIdRow>(
            sql,
            new Dictionary<string, object?>
            {
                ["slug"] = card.Slug,
                ["name"] = card.Name,
                ["description"] = card.Description,
                ["attack"] = card.Attack,
                ["health"] = card.Health,
                ["tier"] = card.Tier,
                ["imagePath"] = card.ImagePath
            },
            cancellationToken);

        return rows.FirstOrDefault()?.Id ?? 0;
    }
    private sealed class CardIdRow
    {
        public int Id { get; set; }
    }
    public async Task<bool> SlugExistsAsync(
    string slug,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT id AS "Id"
        FROM cards
        WHERE slug = @slug
        LIMIT 1;
        """;

        var rows = await _orm.QueryAsync<CardIdRow>(
            sql,
            new Dictionary<string, object?>
            {
                ["slug"] = slug
            },
            cancellationToken);

        return rows.Count > 0;
    }

    public async Task SaveTribesAsync(
    int cardId,
    IReadOnlyList<int> tribeIds,
    CancellationToken cancellationToken = default)
    {
        var sql = new System.Text.StringBuilder();
        var parameters = new Dictionary<string, object?>
        {
            ["cardId"] = cardId
        };

        sql.AppendLine("DELETE FROM cards_tribes WHERE card_id = @cardId;");

        for (int i = 0; i < tribeIds.Count; i++)
        {
            string parameterName = $"tribe{i}";
            parameters[parameterName] = tribeIds[i];

            sql.AppendLine($"""
            INSERT INTO cards_tribes (card_id, tribe_id, is_primary)
            VALUES (@cardId, @{parameterName}, {(i == 0 ? "true" : "false")});
            """);
        }

        await _orm.ExecuteAsync(
            sql.ToString(),
            parameters,
            cancellationToken);
    }
}