using AutomacaoNoticias.Domain.Entities;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Text;
using System.Xml.Linq;

namespace AutomacaoNoticias.Services
{
    public static class RoboticSeleniumExtensions
    {
        public static List<Noticia> ScrapeNoticias(this IWebDriver driver, TimeSpan? timeout = null)
        {
            if (driver == null) throw new ArgumentNullException(nameof(driver));
            var wait = new WebDriverWait(driver, timeout ?? TimeSpan.FromSeconds(30));

            By cardsSelector = By.XPath("//a[.//h2]");
            wait.Until(d => d.FindElements(cardsSelector).Any());

            var cards = driver.FindElements(cardsSelector);
            var noticias = new List<Noticia>();
            int id = 1;

            foreach (var card in cards)
            {
                var titulo = card.FindElements(By.XPath(".//h2|.//h3")).FirstOrDefault()?.Text?.Trim();
                if (string.IsNullOrWhiteSpace(titulo)) continue;

                var subtitulo = card.FindElements(By.XPath(".//p")).FirstOrDefault()?.Text?.Trim() ?? string.Empty;

                noticias.Add(new Noticia
                {
                    Id = id++,
                    TituloNoticia = titulo,
                    SubNoticia = new SubNoticia { TituloSubnoticia = subtitulo }
                });
            }

            return noticias;
        }

        public static string SaveAsTxt(this IEnumerable<Noticia> noticias, string? filePath = null, Encoding? encoding = null)
        {
            if (noticias == null)
                throw new ArgumentNullException(nameof(noticias));

            var list = noticias.ToList();

            if (list.Count == 0)
                return string.Empty;

            encoding ??= Encoding.UTF8;
            filePath ??= Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                "noticias_globo.txt");

            var dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var linhas = list.SelectMany(n => new[] { n.ToString() });
            File.WriteAllLines(filePath, linhas, encoding);
            return filePath;
        }
    }
}

