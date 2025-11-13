using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace HRBoxLibrary.Helper.ApiTools
{
    public static class RestServiceV2
    {
        public static async Task<string> PostAsync(string AppUrl, HttpContext httpContextAccessor, object? contentValue)
        {
            using (var httpClient = new HttpClient())
            {

                Uri targetUri = new Uri(AppUrl + httpContextAccessor.Request.Path.Value);

                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("UTF8"));

                using (var request = new HttpRequestMessage(HttpMethod.Post, targetUri))
                {
                    if (httpContextAccessor.Request.HasFormContentType)
                    {
                        var form = httpContextAccessor.Request.Form;
                        var formData = new MultipartFormDataContent();

                        // Add files
                        foreach (var file in form.Files)
                        {
                            var streamContent = new StreamContent(file.OpenReadStream());
                            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                            formData.Add(streamContent, file.Name, file.FileName);
                        }

                        // Add other fields
                        foreach (var field in form)
                        {
                            formData.Add(new StringContent(field.Value), field.Key);
                        }

                        request.Content = formData;
                    }
                    else
                    {
                    string JsonData = JsonConvert.SerializeObject(contentValue);
                    var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                    request.Content = content;
                    }
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }

                    var result = await httpClient.SendAsync(request);
                    return await HandelResponse(result);
                }
            }
        }
        public static async Task<T> PostAsync<T>(string AppUrl, HttpContext httpContextAccessor, object contentValue)
        {
            using (var httpClient = new HttpClient())
            {

                Uri targetUri = new Uri(AppUrl + httpContextAccessor.Request.Path.Value);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("UTF8"));

                using (var request = new HttpRequestMessage(HttpMethod.Post, targetUri))
                {
                    string JsonData = JsonConvert.SerializeObject(contentValue);
                    var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                    request.Content = content;
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    HttpResponseMessage response = await httpClient.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content.ReadAsStringAsync().Result;
                        T resultContent = JsonConvert.DeserializeObject<T>(responseContent);
                        return resultContent;
                    }
                    else
                    {
                        string errorMessage = !string.IsNullOrWhiteSpace(response.ReasonPhrase) ? response.ReasonPhrase : "Api Call Error";
                        throw new Exception(errorMessage);
                    }
                }
            }
        }

        public static async Task<string> PutAsync(string AppUrl, HttpContext httpContextAccessor, object? contentValue)
        {
            using (var httpClient = new HttpClient())
            {

                Uri targetUri = new Uri(AppUrl + httpContextAccessor.Request.Path.Value);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("UTF8"));

                using (var request = new HttpRequestMessage(HttpMethod.Put, targetUri))
                {
                    string JsonData = JsonConvert.SerializeObject(contentValue);
                    var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                    request.Content = content;
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    var result = await httpClient.SendAsync(request);
                    return await HandelResponse(result);

                }
            }
        }
        public static async Task<T> PutAsync<T>(string AppUrl, HttpContext httpContextAccessor, object contentValue)
        {
            using (var httpClient = new HttpClient())
            {

                Uri targetUri = new Uri(AppUrl + httpContextAccessor.Request.Path.Value);
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                httpClient.DefaultRequestHeaders.AcceptCharset.Add(new StringWithQualityHeaderValue("UTF8"));

                using (var request = new HttpRequestMessage(HttpMethod.Put, targetUri))
                {
                    string JsonData = JsonConvert.SerializeObject(contentValue);
                    var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                    request.Content = content;
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    HttpResponseMessage response = await httpClient.SendAsync(request);
                    var responseContent = response.Content.ReadAsStringAsync().Result;
                    if (response.IsSuccessStatusCode)
                    {
                        T resultContent = JsonConvert.DeserializeObject<T>(responseContent);
                        return resultContent;
                    }
                    else
                    {
                        string errorMessage = !string.IsNullOrWhiteSpace(response.ReasonPhrase) ? response.ReasonPhrase : "Api Call Error";
                        throw new Exception(errorMessage);
                    }
                }
            }
        }


        public static async Task<string> GetAsync(string AppUrl, HttpContext httpContextAccessor)
        {
            string url = string.Concat(httpContextAccessor!.Request.Path.Value, httpContextAccessor.Request.QueryString);
            using (var httpClient = new HttpClient())
            {
                Uri targetUri = new Uri(AppUrl + url);
                using (var request = new HttpRequestMessage(HttpMethod.Get, targetUri))
                {
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    var result = await httpClient.SendAsync(request);
                    return await HandelResponse(result);
                }
            }
        }

        public static async Task<T> GetAsync<T>(string AppUrl, HttpContext httpContextAccessor)
        {
            string url = string.Concat(httpContextAccessor!.Request.Path.Value, httpContextAccessor.Request.QueryString);
            using (var httpClient = new HttpClient())
            {

                Uri targetUri = new Uri(AppUrl + url);


                using (var request = new HttpRequestMessage(HttpMethod.Get, targetUri))
                {
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    HttpResponseMessage response = await httpClient.SendAsync(request);
                    if (response.StatusCode != System.Net.HttpStatusCode.OK)
                        throw new Exception(response.ReasonPhrase);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content.ReadAsStringAsync().Result;
                        T resultContent = JsonConvert.DeserializeObject<T>(responseContent);
                        return resultContent;
                    }
                    else
                    {
                        string errorMessage = !string.IsNullOrWhiteSpace(response.ReasonPhrase) ? response.ReasonPhrase : "Api Call Error";
                        throw new Exception(errorMessage);
                    }
                }
            }
        }

        public static async Task<T> DeleteAsync<T>(string AppUrl, HttpContext httpContextAccessor)
        {
            string url = string.Concat(httpContextAccessor!.Request.Path.Value, httpContextAccessor.Request.QueryString);
            using (var httpClient = new HttpClient())
            {
                Uri targetUri = new Uri(AppUrl + url);
                using (var request = new HttpRequestMessage(HttpMethod.Delete, targetUri))
                {
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    var response = await httpClient.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = response.Content.ReadAsStringAsync().Result;
                        T resultContent = JsonConvert.DeserializeObject<T>(responseContent);
                        return resultContent;
                    }
                    else
                    {
                        string errorMessage = !string.IsNullOrWhiteSpace(response.ReasonPhrase) ? response.ReasonPhrase : "Api Call Error";
                        throw new Exception(errorMessage);
                    }
                }
            }
        }

        public static async Task<string> DeleteAsync(string AppUrl, HttpContext httpContextAccessor)
        {
            string url = string.Concat(httpContextAccessor!.Request.Path.Value, httpContextAccessor.Request.QueryString);

            using (var httpClient = new HttpClient())
            {
                Uri targetUri = new Uri(AppUrl + url);
                using (var request = new HttpRequestMessage(HttpMethod.Delete, targetUri))
                {
                    foreach (var item in httpContextAccessor.Request.Headers)
                    {
                        try
                        {
                            request.Headers.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                    var result = await httpClient.SendAsync(request);
                    return await HandelResponse(result);
                }
            }
        }

        private static async Task<string> HandelResponse(HttpResponseMessage httpResponse)
        {
            var responseContent = await httpResponse.Content.ReadAsStringAsync();
            if (httpResponse.IsSuccessStatusCode)
                return responseContent;
            else if (httpResponse.StatusCode == HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException($"API call failed with status {(int)httpResponse.StatusCode}: {responseContent}");
            else if (httpResponse.StatusCode == HttpStatusCode.NotFound)
                throw new KeyNotFoundException($"API call failed with status {(int)httpResponse.StatusCode}: {responseContent}");
            else if (httpResponse.StatusCode == HttpStatusCode.BadRequest)
                throw new ArgumentException($"API call failed with status {(int)httpResponse.StatusCode}: {responseContent}");
            else
                throw new Exception($"API call failed with status {(int)httpResponse.StatusCode}: {responseContent}");

        }

    }
}
