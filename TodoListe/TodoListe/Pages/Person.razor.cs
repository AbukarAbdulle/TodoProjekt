using Microsoft.AspNetCore.Components;
using TodoListe.Share.DTO;

namespace TodoListe.Pages
{
    public partial class Person
    {
        [Inject]
        protected ILogger<ErrorTest>? _logger { get; set; }
        public string _errorMessage { get; set; }


        public TodoPersonenDTO todoPerson = new TodoPersonenDTO();

        IList<TodoPersonenDTO> todoPersons = new List<TodoPersonenDTO>();

        public async Task CreateNewPerson()
        {
            TodoPersonenDTO newPerson = new TodoPersonenDTO
            {
                Firstname = todoPerson.Firstname,
                Lastname = todoPerson.Lastname
            };

            try
            {
                await _PersonService.AddTodoPersonAsync(newPerson);
                todoPersons = await _PersonService.GetTodoPersonsAsync();
                _errorMessage = "";
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "The person could not be saved.";
                _logger?.LogError(ex, "Exception while creating person.");
                return;
            }

            todoPerson.Firstname = "";
            todoPerson.Lastname = "";
        }

        protected override async Task OnInitializedAsync()
        {
            todoPersons = await _PersonService.GetTodoPersonsAsync();
        }

        private async Task RemoveTodoPerson(TodoPersonenDTO person)
        {
            try
            {
                var success = await _PersonService.DeleteTodoPersonAsync(person.Id);
                if (success)
                {
                    todoPersons = new List<TodoPersonenDTO>(todoPersons);
                    todoPersons.Remove(person);
                    _logger.LogInformation("Successfully removed item with id: " + person.Id);
                }
                else
                {
                    _errorMessage = "Failed to delete the Person on the server.";
                    _logger.LogWarning("Failed to delete item with id: " + person.Id);
                }
            }
            catch (HttpRequestException ex)
            {
                _errorMessage = "An unexpected error occurred during the deletion process.";
                _logger.LogError(ex, "Exception during HTTP request.");
            }
            catch (Exception ex) 
            {
                _errorMessage = "An error occured that we haven't taken into account yet.";
                _logger.LogError(ex, "Unknown Exception during Deletion process.");
            }

        }
    }
}
