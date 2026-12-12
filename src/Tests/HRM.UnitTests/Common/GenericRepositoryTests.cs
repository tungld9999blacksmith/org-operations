using HRM.Common.Errors;
using HRM.Common.Filtering;
using HRM.Common.Pagination;
using HRM.Common.Sorting;

namespace HRM.UnitTests.Common;

public sealed class GenericRepositoryTests
{
    private readonly List<TestTicket> _rows = TestTickets.Create();
    private readonly InMemoryTicketRepository _repo;

    public GenericRepositoryTests() => _repo = new InMemoryTicketRepository(_rows);

    [Fact]
    public async Task Filters_convert_request_strings_and_match_field_names_case_insensitively()
    {
        var result = await _repo.SearchAsync(
        [
            Filter.Eq("status", "pending"),
            Filter.Ge("createdAt", "2026-11-04T08:00:00+07:00"),
        ]);

        var expected = _rows.Where(r => r.Status == TestTicketStatus.Pending && r.CreatedAt >= TestTickets.Base.AddDays(2))
            .OrderBy(r => r.Id).Select(r => r.Id);
        Assert.Equal(expected, result.Select(r => r.Id));
    }

    [Fact]
    public async Task In_NotIn_IsNull_and_like_patterns()
    {
        Assert.Equal(new long[] { 2, 3, 5 }, (await _repo.FindInAsync("Id", new[] { 5, 3, 2 })).Select(r => r.Id));
        Assert.Empty(await _repo.FindInAsync("Id", Array.Empty<long>()));
        Assert.Equal(25 - 3, await _repo.CountAsync([Filter.NotIn("Id", new long[] { 1, 2, 3 })]));
        Assert.Equal(_rows.Count(r => r.Note is null), await _repo.CountAsync([Filter.IsNull("Note")]));

        // Simple pattern → Contains on lower-cased text.
        Assert.Equal(_rows.Count(r => r.Title.StartsWith("Nghỉ")), await _repo.CountAsync([Filter.ILike("title", "%NGHỈ PHÉP%")]));

        // Pattern with '_' → regex fallback (in memory only).
        Assert.Equal(new long[] { 10, 11, 13, 14, 16, 17, 19 }, (await _repo.SearchAsync([Filter.Like("Title", "Đăng ký OT 1_")])).Select(r => r.Id));
    }

    [Fact]
    public async Task Unknown_field_and_bad_value_are_rejected()
    {
        await Assert.ThrowsAsync<UnknownFieldException>(() => _repo.SearchAsync([Filter.Eq("PasswordHash", "x")]));
        await Assert.ThrowsAsync<UnknownFieldException>(() => _repo.SearchAsync(orderBy: [SortField.Parse("-secret")]));
        await Assert.ThrowsAsync<InvalidFilterValueException>(() => _repo.SearchAsync([Filter.Eq("Priority", "cao")]));
    }

    [Fact]
    public async Task Offset_page_reports_totals()
    {
        var page = await _repo.PaginateOffsetAsync(new OffsetPageRequest(Page: 3, PageSize: 10, OrderBy: [SortField.Desc("Id")]));

        Assert.Equal(new long[] { 5, 4, 3, 2, 1 }, page.Items.Select(r => r.Id));
        Assert.Equal(25, page.Total);
        Assert.Equal(3, page.TotalPages);
        Assert.False(page.HasNext);
        Assert.True(page.HasPrevious);

        await Assert.ThrowsAsync<InvalidPageRequestException>(() => _repo.PaginateOffsetAsync(new OffsetPageRequest(Page: 0)));
        await Assert.ThrowsAsync<InvalidPageRequestException>(() => _repo.PaginateOffsetAsync(new OffsetPageRequest(PageSize: 51)));
    }

    [Fact]
    public async Task Keyset_walks_every_row_once_with_sort_ties()
    {
        var sort = new[] { SortField.Desc("CreatedAt") };
        var expected = _rows.OrderByDescending(r => r.CreatedAt).ThenBy(r => r.Id).Select(r => r.Id).ToList();

        var seen = new List<long>();
        IReadOnlyDictionary<string, object?>? after = null;
        do
        {
            var page = await _repo.PaginateKeysetAsync(new KeysetPageRequest(Limit: 4, After: after, OrderBy: sort));
            seen.AddRange(page.Items.Select(r => r.Id));
            after = page.NextKey;
        }
        while (after is not null);

        Assert.Equal(expected, seen);
    }

    [Fact]
    public async Task Keyset_rejects_nullable_sort_field_and_wrong_keys()
    {
        await Assert.ThrowsAsync<InvalidPageRequestException>(() =>
            _repo.PaginateKeysetAsync(new KeysetPageRequest(OrderBy: [SortField.Asc("Note")])));

        await Assert.ThrowsAsync<InvalidPageRequestException>(() =>
            _repo.PaginateKeysetAsync(new KeysetPageRequest(After: new Dictionary<string, object?> { ["CreatedAt"] = TestTickets.Base })));
    }

    [Theory]
    [InlineData("-createdAt")]
    [InlineData("title")]
    [InlineData("externalId")]
    [InlineData("status,-priority")]
    public async Task Cursor_walks_forward_then_back_to_the_same_pages(string sortSpec)
    {
        var sort = SortField.ParseList(sortSpec);
        var filters = new[] { Filter.Ne("Status", TestTicketStatus.Rejected) };
        var expectedCount = _rows.Count(r => r.Status != TestTicketStatus.Rejected);

        var forward = new List<CursorPage<TestTicket>>();
        string? cursor = null;
        do
        {
            var page = await _repo.PaginateCursorAsync(new CursorPageRequest(Limit: 5, Cursor: cursor, Filters: filters, OrderBy: sort));
            forward.Add(page);
            cursor = page.NextCursor;
        }
        while (cursor is not null);

        var allIds = forward.SelectMany(p => p.Items).Select(r => r.Id).ToList();
        Assert.Equal(expectedCount, allIds.Count);
        Assert.Equal(allIds.Count, allIds.Distinct().Count());
        Assert.False(forward[0].HasPrevious);
        Assert.True(forward[^1].HasPrevious);

        // Walk back from the last page.
        var back = forward[^1].PrevCursor;
        for (var i = forward.Count - 2; i >= 0; i--)
        {
            var page = await _repo.PaginateCursorAsync(new CursorPageRequest(Limit: 5, Cursor: back, Filters: filters, OrderBy: sort));
            Assert.Equal(forward[i].Items.Select(r => r.Id), page.Items.Select(r => r.Id));
            Assert.True(page.HasNext);
            back = page.PrevCursor;
        }

        Assert.Null(back);
    }

    [Fact]
    public async Task Cursor_for_another_sort_or_garbage_is_rejected()
    {
        var first = await _repo.PaginateCursorAsync(new CursorPageRequest(Limit: 5, OrderBy: [SortField.Desc("CreatedAt")]));

        await Assert.ThrowsAsync<InvalidCursorException>(() =>
            _repo.PaginateCursorAsync(new CursorPageRequest(Cursor: first.NextCursor, OrderBy: [SortField.Asc("Title")])));
        await Assert.ThrowsAsync<InvalidCursorException>(() =>
            _repo.PaginateCursorAsync(new CursorPageRequest(Cursor: "not-a-cursor!!")));

        var forged = CursorCodec.Encode(new Cursor(
            new Dictionary<string, string?> { ["CreatedAt"] = "hôm qua", ["Id"] = "1" }, CursorDirection.Next, "-CreatedAt,Id"));
        await Assert.ThrowsAsync<InvalidCursorException>(() =>
            _repo.PaginateCursorAsync(new CursorPageRequest(Cursor: forged, OrderBy: [SortField.Desc("CreatedAt")])));
    }

    [Fact]
    public async Task Update_converts_values_and_refuses_primary_key()
    {
        var updated = await _repo.UpdateByIdAsync(7, new Dictionary<string, object?> { ["status"] = "Approved", ["priority"] = "2" });
        Assert.Equal(TestTicketStatus.Approved, updated.Status);
        Assert.Equal(2, updated.Priority);

        await Assert.ThrowsAsync<InvalidFilterValueException>(() =>
            _repo.UpdateByIdAsync(7, new Dictionary<string, object?> { ["Id"] = 99 }));
        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            _repo.UpdateByIdAsync(999, new Dictionary<string, object?> { ["Priority"] = 1 }));
    }

    [Fact]
    public async Task Add_and_delete_stage_on_the_source()
    {
        await _repo.AddAsync(new TestTicket { Id = 100, Title = "Giải trình chấm công", CreatedAt = TestTickets.Base });
        Assert.True(await _repo.ExistsAsync([Filter.Eq("Id", 100)]));

        Assert.True(await _repo.DeleteByIdAsync(100));
        Assert.False(await _repo.DeleteByIdAsync(100));
        Assert.Null(await _repo.GetByIdAsync(100));
    }
}
