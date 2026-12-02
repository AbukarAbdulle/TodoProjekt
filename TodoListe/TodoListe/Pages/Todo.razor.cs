using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;
using TodoListe.Share.DTO;

namespace TodoListe.Pages
{
    public partial class Todo
    {
        [Inject]
        protected ILogger<ErrorTest>? _logger { get; set; }
        public string _errorMessage { get; set; }
        public TodoItemDTO item = new TodoItemDTO();
        IList<TodoItemDTO> todoItems = new List<TodoItemDTO>();
        private bool isEditMode = false;
        private int editingItemId = 0;

        public async Task CreateNewItem()
        {
            TodoItemDTO newItem = new TodoItemDTO
            {
                Name = item.Name,
                Description = item.Description,
                PersonId = item.PersonId,
                PriorityId = item.PriorityId,
                StatusId = item.StatusId,
                DueDate = DateTime.Today,
                EditId = item.EditId
            };

            try
            {
                await _TodoService.AddTodoItemAsync(newItem);
                todoItems = await _TodoService.GetTodoItemsAsync();
                _errorMessage = "";
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "The task could not be saved. Check Status, Priority and Person ID.";
                _logger?.LogError(ex, "Exception while creating item.");
                return;
            }

            item.Name = "";
            item.Description = "";
            item.StatusId = 1;
            item.PriorityId = 1;
            item.PersonId = 1;
            item.EditId = 1;

        }


        protected override async Task OnInitializedAsync()
        {
            todoItems = await _TodoService.GetTodoItemsAsync();
        }
        private void EditTodoItem(TodoItemDTO todo)
        {
            item = new TodoItemDTO
            {
                Id = todo.Id,
                Name = todo.Name,
                Description = todo.Description,
                PersonId = todo.PersonId,
                PriorityId = todo.PriorityId,
                StatusId = todo.StatusId,
                DueDate = todo.DueDate,
                IsCompleted = todo.IsCompleted
            };
            isEditMode = true;
            editingItemId = todo.Id;
        }

        private async Task SaveTodoItem()
        {
            if (isEditMode)
            {
                var existingItem = todoItems.FirstOrDefault(t => t.Id == editingItemId);
                if (existingItem != null)
                {
                    existingItem.Name = item.Name;
                    existingItem.Description = item.Description;
                    existingItem.PersonId = item.PersonId;
                    existingItem.PriorityId = item.PriorityId;
                    existingItem.StatusId = item.StatusId;
                    existingItem.DueDate = item.DueDate;
                    existingItem.IsCompleted = item.IsCompleted;

                    try
                    {
                        await _TodoService.UpdateTodoItemAsync(existingItem);
                        _errorMessage = "";
                    }
                    catch (HttpRequestException ex)
                    {
                        _errorMessage = "The changes could not be saved.";
                        _logger?.LogError(ex, "Exception while updating item.");
                    }
                }

                isEditMode = false;
                editingItemId = 0;
            }
            else
            {
                await CreateNewItem();
            }

            item = new TodoItemDTO();
        }

        private async Task RemoveTodoItem(TodoItemDTO item)
        {
            try
            {
                var success = await _TodoService.DeleteTodoItemAsync(item.Id);
                if (success)
                {
                    todoItems = new List<TodoItemDTO>(todoItems);
                    _logger.LogInformation("Successfully removed item with id: " + item.Id);
                    todoItems.Remove(item);
                }
                else
                {
                    _errorMessage = "Failed to delete the item on the server.";
                    _logger.LogWarning("Failed to delete item with id: " + item.Id);
                }
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "An unexpected error occurred during the deletion process.";
                _logger.LogError(ex, "Exception during HTTP request.");
            }
        }
    }
}
