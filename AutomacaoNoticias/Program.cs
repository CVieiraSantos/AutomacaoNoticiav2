
using AutomacaoNoticias.Services;
using OpenQA.Selenium.Chrome;

var options = new ChromeOptions();
options.AddArgument("--start-maximized");

using var driver = new ChromeDriver(options);
driver.Navigate().GoToUrl("https://www.globo.com");

var noticias = driver.ScrapeNoticias();

if (noticias.Count == 0)
    throw new InvalidOperationException("Não há notícias para salvar. Operação de gravação abortada.");

var caminho = noticias.SaveAsTxt();
try { driver.Quit(); } catch { }