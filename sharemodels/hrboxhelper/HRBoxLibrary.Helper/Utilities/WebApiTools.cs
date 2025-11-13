using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRBoxLibrary.Helper.Utilities
{
    public class WebApiTools
    {
        private readonly string _apiBasicUri = string.Empty;
        public WebApiTools(string apiBasicUri)
        {
            _apiBasicUri = apiBasicUri;
        }
        public async Task<string> Post(string url, string contentValue)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiBasicUri);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                var result = await client.PostAsync(url, content);
                var responseContent = result.Content.ReadAsStringAsync().Result;
                return responseContent;
            }
        }
        public async Task<string> Put(string url, string contentValue)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiBasicUri);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                var result = await client.PutAsync(url, content);
                return "";
            }
        }
        public async Task<T> Get<T>(string url, List<HeadersDTO> Headers)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiBasicUri);
                foreach (var item in Headers)
                {
                    try
                    {
                        client.DefaultRequestHeaders.Add(item.Name, item.Value);
                    }
                    catch
                    {
                    }
                }
                var result = await client.GetAsync(url);
                result.EnsureSuccessStatusCode();
                string resultContentString = await result.Content.ReadAsStringAsync();
                T resultContent = JsonConvert.DeserializeObject<T>(resultContentString);
                return resultContent;
            }
        }
        public async Task Delete(string url)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_apiBasicUri);
                var result = await client.DeleteAsync(url);
                result.EnsureSuccessStatusCode();
            }
        }

    }
}
