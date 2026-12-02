using Microsoft.AspNetCore.Components;
using TodoListe.Share.DTO;

namespace TodoListe.Pages
{
    public partial class Status
    {
        [Inject]
        protected ILogger<ErrorTest>? _logger { get; set; }
        public string _errorMessage { get; set; }


        private TodoStatusDTO todoStatus = new TodoStatusDTO();

        IList<TodoStatusDTO> todoStatuse = new List<TodoStatusDTO>();

        public async Task CreateNewStatus()
        {
            TodoStatusDTO newStatus = new TodoStatusDTO
            {
                Name = todoStatus.Name,
                Description = todoStatus.Description,
            };

            try
            {
                await _StatusService.AddTodoStatusAsync(newStatus);
                todoStatuse = await _StatusService.GetTodoStatusAsync();
                _errorMessage = "";
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "The status could not be saved.";
                _logger?.LogError(ex, "Exception while creating status.");
                return;
            }

            todoStatus.Name = "";
            todoStatus.Description = "";
        }

        protected override async Task OnInitializedAsync()
        {
            todoStatuse = await _StatusService.GetTodoStatusAsync();
        }

        private async Task RemoveTodoStatus(TodoStatusDTO status)
        {
            try
            {
                var success = await _StatusService.DeleteTodoStatusAsync(status.Id);
                if (success)
                {
                    todoStatuse = new List<TodoStatusDTO>(todoStatuse);
                    todoStatuse.Remove(status);
                    _logger.LogInformation("Successfully removed item with id: " + status.Id);
                }
                else
                {
                    _errorMessage = "Failed to delete the Status on the server.";
                    _logger.LogWarning("Failed to delete item with id: " + status.Id);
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
