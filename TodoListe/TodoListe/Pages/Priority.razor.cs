using Microsoft.AspNetCore.Components;
using TodoListe.Share.DTO;
namespace TodoListe.Pages
{
    public partial class Priority
    {
        [Inject]
        protected ILogger<ErrorTest>? _logger { get; set; }
        public string _errorMessage { get; set; }

        private TodoPriorityDTO todoPriority = new TodoPriorityDTO();

        IList<TodoPriorityDTO> todoPriorities = new List<TodoPriorityDTO>();
        public async Task CreateNewPriority()
        {
            if (string.IsNullOrEmpty(todoPriority.Name))
            {
                return;
            }

            TodoPriorityDTO newPriority = new TodoPriorityDTO
            {
                Name = todoPriority.Name,
                ItemId = todoPriority.ItemId
            };

            try
            {
                await _PriorityService.AddTodoPriorityAsync(newPriority);
                todoPriorities = await _PriorityService.GetTodoPrioritysAsync();
                _errorMessage = "";
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "The priority could not be saved.";
                _logger?.LogError(ex, "Exception while creating priority.");
                return;
            }

            todoPriority.Name = "";
            todoPriority.ItemId = 0;
        }

        protected override async Task OnInitializedAsync()
        {
            todoPriorities = await _PriorityService.GetTodoPrioritysAsync();
        }

        private async Task RemoveTodoPriority(TodoPriorityDTO priority)
        {
            try
            {
                var success = await _PriorityService.DeleteTodoPriorityAsync(priority.Id);
                if (success)
                {
                    todoPriorities = new List<TodoPriorityDTO>(todoPriorities);
                    todoPriorities.Remove(priority);
                    _logger.LogInformation("Successfully removed item with id: " + priority.Id);
                }
                else
                {
                    _errorMessage = "Failed to delete the Priority on the server.";
                    _logger.LogWarning("Failed to delete item with id: " + priority.Id);
                }
            }
            catch (HttpRequestException httpEx)
            {
                _errorMessage = "An unexpected error occurred during the deletion process.";
                _logger.LogError(httpEx, "Exception during HTTP request.");
            }
        }

    }
}
