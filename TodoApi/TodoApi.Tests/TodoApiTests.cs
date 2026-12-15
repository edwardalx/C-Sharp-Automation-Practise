using System.Net;
using System.Net.Http.Json;
using TodoApi;

namespace TodoApi.Tests;

public class TodoApiTests
{
    [Fact]
    public async Task CreateTodo_ThenGetTodo_PersistsTheNewTodo()
    {
        await using var factory = new TodoApiFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/todoitems/",
            new TodoItemDTO { Name = "Learn integration testing", IsComplete = false });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);

        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoItemDTO>();
        Assert.NotNull(createdTodo);
        Assert.True(createdTodo.Id > 0);
        Assert.Equal("Learn integration testing", createdTodo.Name);
        Assert.False(createdTodo.IsComplete);

        var getResponse = await client.GetAsync($"/todoitems/{createdTodo.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var savedTodo = await getResponse.Content.ReadFromJsonAsync<TodoItemDTO>();
        Assert.NotNull(savedTodo);
        Assert.Equal(createdTodo.Id, savedTodo.Id);
        Assert.Equal(createdTodo.Name, savedTodo.Name);
        Assert.Equal(createdTodo.IsComplete, savedTodo.IsComplete);
    }

    [Fact]
    public async Task GetCompleteTodos_ReturnsOnlyCompletedTodos()
    {
        await using var factory = new TodoApiFactory();
        using var client = factory.CreateClient();

        await client.PostAsJsonAsync(
            "/todoitems/",
            new TodoItemDTO { Name = "Finished todo", IsComplete = true });
        await client.PostAsJsonAsync(
            "/todoitems/",
            new TodoItemDTO { Name = "Open todo", IsComplete = false });

        var response = await client.GetAsync("/todoitems/complete");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var todos = await response.Content.ReadFromJsonAsync<TodoItemDTO[]>();
        Assert.NotNull(todos);
        var todo = Assert.Single(todos);
        Assert.Equal("Finished todo", todo.Name);
        Assert.True(todo.IsComplete);
    }

    [Fact]
    public async Task UpdateTodo_ThenDeleteTodo_ChangesAndRemovesSavedState()
    {
        await using var factory = new TodoApiFactory();
        using var client = factory.CreateClient();

        var createResponse = await client.PostAsJsonAsync(
            "/todoitems/",
            new TodoItemDTO { Name = "Write draft", IsComplete = false });
        var createdTodo = await createResponse.Content.ReadFromJsonAsync<TodoItemDTO>();
        Assert.NotNull(createdTodo);

        var updateResponse = await client.PutAsJsonAsync(
            $"/todoitems/{createdTodo.Id}",
            new TodoItemDTO { Name = "Write final", IsComplete = true });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getResponse = await client.GetAsync($"/todoitems/{createdTodo.Id}");
        var updatedTodo = await getResponse.Content.ReadFromJsonAsync<TodoItemDTO>();
        Assert.NotNull(updatedTodo);
        Assert.Equal("Write final", updatedTodo.Name);
        Assert.True(updatedTodo.IsComplete);

        var deleteResponse = await client.DeleteAsync($"/todoitems/{createdTodo.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var deletedGetResponse = await client.GetAsync($"/todoitems/{createdTodo.Id}");
        Assert.Equal(HttpStatusCode.NotFound, deletedGetResponse.StatusCode);
    }
}
