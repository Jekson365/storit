using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http.Headers;

namespace Desktop.boredom.api.Helper
{
    public class ImageHelper
    {
        public async void ReduceImageQuality(string fileName,string filePath,int FolderId)
        {
            string url = "http://127.0.0.1:5000/upload";


            using HttpClient client = new HttpClient();
            using var multipartContent = new MultipartFormDataContent();

            using var FileStream = File.OpenRead(filePath);
            var fileContent = new StreamContent(FileStream);

            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

            multipartContent.Add(fileContent, "image", fileName);
            multipartContent.Add(new StringContent(FolderId.ToString()), "folder_id");
            multipartContent.Add(new StringContent(fileName), "file_name");

            try
            {
            HttpResponseMessage response = await client.PostAsync(url, multipartContent);
            
            response.EnsureSuccessStatusCode();

            string responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Response: " + responseBody);
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}