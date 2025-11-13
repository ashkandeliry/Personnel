using HRBoxLibrary.Helper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using static HRBoxLibrary.Helper.Utilities.ResultModel;

namespace HRBoxLibrary.Helper.ApiTools
{
    public static class RestService
    {

        public static async Task<string> Post(string AppUrl, string url, string contentValue, IHeaderDictionary Headers)
        {
            using (HttpClient client = new HttpClient())
            {
                if (Headers != null)
                {
                    foreach (var item in Headers)
                    {
                        if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                        {
                            continue;
                        }
                        try
                        {
                            client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                }

                client.BaseAddress = new Uri(AppUrl);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                var result = await client.PostAsync(url, content);
                var responseContent = result.Content.ReadAsStringAsync().Result;
                return responseContent;
            }
        }
        public static async Task<HttpResponseMessage> PostAsync(string AppUrl, string url, string contentValue, IHeaderDictionary Headers)
        {
            using (HttpClient client = new HttpClient())
            {
                if (Headers != null)
                {
                    foreach (var item in Headers)
                    {
                        if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                        {
                            continue;
                        }
                        try
                        {
                            client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                }

                client.BaseAddress = new Uri(AppUrl);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                return await client.PostAsync(url, content);
            }
        }
        public static async Task<T> Post<T>(string AppUrl, string url, string contentValue, IHeaderDictionary Headers)
        {
            var data = await Post(AppUrl, url, contentValue, Headers);
            T resultContent = JsonConvert.DeserializeObject<T>(data);
            return resultContent;
        }
        public static async Task<object> PutAsync(string AppUrl, string url, string contentValue, IHeaderDictionary Headers)
        {
            using (HttpClient client = new HttpClient())
            {
                if (Headers != null)
                {
                    foreach (var item in Headers)
                    {
                        if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                        {
                            continue;
                        }
                        try
                        {
                            client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                        }
                        catch
                        {
                        }
                    }
                }

                client.BaseAddress = new Uri(AppUrl);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                return await client.PutAsync(url, content);
            }
        }

        public static async Task<string> Put(string AppUrl, string url, string contentValue)
        {
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                var content = new StringContent(contentValue, Encoding.UTF8, "application/json");
                var result = await client.PutAsync(url, content);
                var responseContent = result.Content.ReadAsStringAsync().Result;
                return responseContent;
            }
        }
        public static async Task<string> GetApiJson(string AppUrl, string url, IHeaderDictionary Headers)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                foreach (var item in Headers)
                {
                    if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                    {
                        continue;
                    }
                    try
                    {
                        client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                    }
                    catch
                    {
                    }
                }
                var result = await client.GetAsync(url);
                var responseContent = result.Content.ReadAsStringAsync().Result;
                return responseContent;
            }
        }

        public static async Task<object> GetAsync(string AppUrl, string url, IHeaderDictionary Headers)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                foreach (var item in Headers)
                {
                    if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                    {
                        continue;
                    }
                    try
                    {
                        client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                    }
                    catch
                    {
                    }
                }
                return await client.GetAsync(url);
            }
        }
        
        public static async Task<object> DeleteAsync(string AppUrl, string url, IHeaderDictionary Headers)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                foreach (var item in Headers)
                {
                    if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                    {
                        continue;
                    }
                    try
                    {
                        client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
                    }
                    catch
                    {
                    }
                }
                return await client.DeleteAsync(url);
            }
        }
        public static async Task<T> Get<T>(string AppUrl, string url, IHeaderDictionary Headers)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                foreach (var item in Headers)
                {
                    if (item.Key == "Content-Length" || item.Key == "Content-Type" || item.Key == "Host")
                    {
                        continue;
                    }
                    try
                    {
                        client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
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
        
        public static async Task Delete(string AppUrl, string url)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(AppUrl);
                var result = await client.DeleteAsync(url);
                result.EnsureSuccessStatusCode();
            }
        }
        public static async Task<Guid> SendFile(string AppUrl, string url, IFormFile VideoFile, int assetType)
        {
            using (var client = new HttpClient())
            {
                var formData = new MultipartFormDataContent();
                var fileContent = new StreamContent(VideoFile.OpenReadStream());
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
                formData.Add(fileContent, "file", VideoFile.FileName);
                formData.Add(new StringContent(assetType.ToString()), "assetType");
                HttpResponseMessage response = await client.PostAsync(AppUrl + url, formData);
                var finalResult = JsonConvert.DeserializeObject<ApiResult<GuidResult>>(response.Content.ReadAsStringAsync().Result);
                if (finalResult == null || finalResult.IsSuccess == false || response.IsSuccessStatusCode == false)
                {
                    throw new Exception("خطایی در بارگذاری فایل اتفاق افتاد");
                }
                return finalResult.Data.Data;
            }
        }
    }


}
