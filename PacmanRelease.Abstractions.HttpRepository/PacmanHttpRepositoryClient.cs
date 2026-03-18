using PacmanRelease.Abstractions.HttpRepository.Exceptions;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PacmanRelease.Abstractions.HttpRepository
{

    /// <summary>
    /// Abstract Typed Http Client
    /// </summary>
    /// <remarks>
    /// https://docs.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests
    /// </remarks>
    /// <example>
    /// 
    /// Dependency injection
    /// 
    /// <code>
    ///     services.AddHttpClient<SomeRealClient>();
    /// </code>
    /// 
    /// Implementation
    /// <code>
    /// public class SomeRealClient: PacmanHttpRepositoryClient
    /// {
    ///     public SomeRealClient(
    ///          ILogger<SomeRealClient> logger,
    ///          SomeRealClientSettings settings,
    ///          HttpClient httpClient
    ///        )
    ///          :base(settings, httpClient)
    ///      {
    ///            this.logger = logger;
    ///            this.settings = settings;
    ///
    ///            _SetDefRequest();
    ///      }
    ///      
    ///     public Task<TResponseObject>
    ///         GetAsync<TResponseObject>(string localPath)
    ///         where TResponseObject : class
    ///     {
    ///         return _GetAsync<TResponseObject>(
    ///             localPath
    ///             );
    ///     }
    /// }
    ///     
    /// </code>
    /// </example>

    public abstract class PacmanHttpRepositoryClient
    {
        protected PacmanHttpRepositoryClientSettings settings { get; }
        protected HttpClient http { get; }

        virtual protected string _headerUserAgent => nameof(this.GetType);
        virtual protected string _headerAccept => "application/json";

        public PacmanHttpRepositoryClient(
            PacmanHttpRepositoryClientSettings settings,
            HttpClient httpClient)
        {
            this.settings = settings;
            this.http = httpClient;
        }


        /// <summary>
        /// 
        /// </summary>
        virtual protected void _SetDefRequest()
        {
            http.BaseAddress = new Uri(settings.ConnectionString);
            http.DefaultRequestHeaders.Add("Accept", _headerAccept);
            http.DefaultRequestHeaders.Add("User-Agent", _headerUserAgent);

            if (settings.AuthenticationMethod != null)
            {
                http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue(
                        settings.AuthenticationMethod, settings.AuthenticationToken);
            }
        }

        virtual protected HttpRequestMessage _GetDefRequest(Uri uri, HttpMethod method)
        {
            var result = new HttpRequestMessage(method, uri);

            if (!String.IsNullOrEmpty(settings.AuthenticationMethod))
            {
                result.Headers.Add(settings.AuthenticationMethod, settings.AuthenticationToken);
            }

            result.Headers.Add("Accept", _headerAccept);
            result.Headers.Add("User-Agent", _headerUserAgent);

            return result;
        }

        virtual protected HttpRequestMessage _GetDefRequest(Uri uri)
        {
            return _GetDefRequest(uri, HttpMethod.Get);
        }

        virtual protected ByteArrayContent 
            _GetJsonContent<TJsonContent>(
                TJsonContent content) 
        {
            byte[] byteContent = JsonSerializer.SerializeToUtf8Bytes<TJsonContent>(
                content,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true
                });

            var byteArrayContent = new ByteArrayContent(byteContent);
            byteArrayContent.Headers.ContentType
                = new MediaTypeHeaderValue("application/json");

            return byteArrayContent;
        }


        virtual protected async Task<TResponseObject>
            _ProcessResponse<TResponseObject>(
                HttpResponseMessage response,
                Action<string, string, HttpStatusCode> errorAction,
                string url)
                    where TResponseObject : class
        {
            if (response.IsSuccessStatusCode)
            {

                if (response.Content is object)
                {

                    using (var stream = await response.Content.ReadAsStreamAsync())
                    {

                        return await JsonSerializer.DeserializeAsync<TResponseObject>(
                            stream,
                            new JsonSerializerOptions()
                            {
                                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                            });
                    }
                }
            }
            else
            {
                errorAction(url,
                    response.ReasonPhrase,
                    response.StatusCode);
            }

            return default(TResponseObject);
        }

        virtual protected async Task<TResponseObject>
            _SendAsync<TResponseObject>(HttpRequestMessage request,
                Action<string, string, HttpStatusCode> errorAction)
                    where TResponseObject : class
        {
            using (var response = await http.SendAsync(request,
                HttpCompletionOption.ResponseHeadersRead))
            {
                return await _ProcessResponse<TResponseObject>(
                    response,
                    errorAction,
                    request.RequestUri.ToString()
                    );
            }
        }

        virtual protected Task<TResponseObject>
            _SendAsync<TResponseObject>(HttpRequestMessage request)
                where TResponseObject : class
        {
            return _SendAsync<TResponseObject>(
                request,
                _GetErrorAction
                );
        }

        virtual protected async Task<TResponseObject>
            _GetAsync<TResponseObject>(string localPath,
                Action<string, string, HttpStatusCode> errorAction)
                    where TResponseObject : class
        {
            using (var response = await http.GetAsync(localPath,
                    HttpCompletionOption.ResponseHeadersRead))
            {
                return await _ProcessResponse<TResponseObject>(
                    response,
                    errorAction,
                    (new Uri(http.BaseAddress, localPath)).ToString()
                    );
            }
        }

        virtual protected Task<TResponseObject>
            _GetAsync<TResponseObject>(string localPath)
                    where TResponseObject : class
        {
            return _GetAsync<TResponseObject>(
                localPath,
                _GetErrorAction
                );
        }

        virtual protected Action<string, string, HttpStatusCode> 
            _GetErrorAction
        {
            get
            {
                return (url, reason, statusCode) =>
                {
                    throw new
                        PacmanHttpRepositoryException(
                            url,
                            reason,
                            Convert.ToString((int)statusCode)
                            );
                };
            }
        }
    }
}
