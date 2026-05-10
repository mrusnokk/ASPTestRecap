using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace ASPTestRecap
{
    using Models;
    public class Api
    {
        private string _url = "https://csharp.janjanousek.cz/api/osm-xml/";

        public async Task<Zaznam> getData(string psc) {
            using (HttpClient cl = new HttpClient()) {
                cl.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "VSB");
                var x = new Dictionary<string, string>()
                {
                    {"postalcode",psc}
                };
                //var y = JsonSerializer.Serialize(x);
                //var content = new StringContent(y, Encoding.UTF8, "application/json");
                var content = JsonContent.Create(x);
                HttpResponseMessage res = await cl.PostAsync(_url,content);
                Console.WriteLine((int)res.StatusCode);
                string xml = await res.Content.ReadAsStringAsync();
                File.WriteAllText("prisnetajne.xml", xml);

                Zaznam z = new Zaznam();
                z.Psc = psc;
                XDocument output = XDocument.Parse(xml);
                z.Okres = (string)output.Descendants("place").FirstOrDefault().Element("county");
                //z.Okres = z.Okres.Substring("okres ".Length);
                z.Okres = z.Okres.Replace("okres ", "");
                Console.WriteLine(z.Okres);

                return z;

            }
        }
    }
}
