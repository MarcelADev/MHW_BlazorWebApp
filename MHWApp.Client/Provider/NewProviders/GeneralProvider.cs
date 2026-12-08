using MHWApp.Library.Exceptions;
using System.Net;
using System.Net.Http.Json;
using static MHWApp.Client.Utils.ProviderUtils;

namespace MHWApp.Client.Provider.NewProviders
{

    public class GeneralProvider<T>(
        IHttpClientFactory httpClientFactory,
        ILogger<GeneralProvider<T>> logger)
        where T : class
    {
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("AuthAndResp");
        private readonly ILogger<GeneralProvider<T>> _logger = logger;

        public async Task<List<T>> GetListAsync(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                return await response.Content.ReadFromJsonAsync<List<T>>()
                    ?? throw new EntityWasNullException();
            }

            LogUnexpectedResponse(response.StatusCode, _logger);
            throw new UnexpectedResponseException(response.StatusCode.ToString());
        }

        public async Task CreateAsync(T entity, string endpoint)
        {
            var response = await _httpClient.PostAsJsonAsync(endpoint, entity);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                _logger.LogInformation("Entity already exists");
                throw new EntityAlreadyExistsException();
            }

            if (response.StatusCode == HttpStatusCode.Created)
            {
                var newEntity = await response.Content.ReadFromJsonAsync<T>();

                if (newEntity is null)
                {
                    _logger.LogInformation(
                        "Received 201 HTTP Statuscode, but the entity was null");

                    throw new EntityWasNullException();
                }

                _logger.LogInformation("Entity was successfully created");
                return;
            }

            LogUnexpectedResponse(response.StatusCode, _logger);
            throw new UnexpectedResponseException(response.StatusCode.ToString());
        }

        public async Task UpdateAsync(int entityId, T updatedEntity, string endpoint)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"{endpoint}/{entityId}", updatedEntity);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation(
                    "Entity couldn't be updated, because it wasn't found: Id={Id}",
                    entityId);

                throw new EntityWasNotFoundException();
            }

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return;
            }

            LogUnexpectedResponse(response.StatusCode, _logger);
            throw new UnexpectedResponseException(response.StatusCode.ToString());
        }

        public async Task<bool> RemoveAsync(int entityId, string endpoint)
        {
            var response = await _httpClient.DeleteAsync(
                $"{endpoint}/{entityId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation(
                    "Entity couldn't be deleted, because it wasn't found: Id={Id}",
                    entityId);

                return false;
            }

            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return true;
            }

            LogUnexpectedResponse(response.StatusCode, _logger);
            throw new UnexpectedResponseException(response.StatusCode.ToString());
        }
    }

}
