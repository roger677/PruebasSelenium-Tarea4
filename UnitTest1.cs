using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.IO;

namespace PruebasSelenium
{
    public class PruebasAutomatizadas
    {
        private IWebDriver driver;
        private static ExtentReports extent;
        private ExtentTest test;
        private string urlApp = "file:///" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "index.html").Replace("\\", "/");

        [OneTimeSetUp]
        public void IniciarReporte()
        {
            string rutaReporte = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReportePruebas.html");
            var htmlReporter = new ExtentSparkReporter(rutaReporte);
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        [SetUp]
        public void AbrirNavegador()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
            driver.Navigate().GoToUrl(urlApp);
        }

        private void IniciarSesionValida()
        {
            driver.FindElement(By.Id("usuario")).SendKeys("admin");
            driver.FindElement(By.Id("password")).SendKeys("1234");
            driver.FindElement(By.Id("btn-login")).Click();
        }

        // HU-01: LOGIN 
        [Test]
        public void HU01_Login_CaminoFeliz()
        {
            IniciarSesionValida();
            Assert.That(driver.FindElement(By.Id("vista-crud")).Displayed, Is.True);
            test.Pass("Login exitoso con credenciales válidas.");
        }

        [Test]
        public void HU01_Login_PruebaNegativa()
        {
            driver.FindElement(By.Id("usuario")).SendKeys("admin");
            driver.FindElement(By.Id("password")).SendKeys("clave_mala");
            driver.FindElement(By.Id("btn-login")).Click();

            string mensaje = driver.FindElement(By.Id("msg-login")).Text;
            Assert.That(mensaje, Is.EqualTo("Credenciales inválidas."));
            test.Pass("El sistema rechazó credenciales incorrectas.");
        }

        [Test]
        public void HU01_Login_PruebaLimites()
        {
            driver.FindElement(By.Id("usuario")).SendKeys(new string('a', 55));
            driver.FindElement(By.Id("password")).SendKeys("1234");
            driver.FindElement(By.Id("btn-login")).Click();

            string mensaje = driver.FindElement(By.Id("msg-login")).Text;
            Assert.That(mensaje, Does.Contain("Máximo 50 caracteres"));
            test.Pass("El sistema validó el límite de 50 caracteres en el login.");
        }

        //  HU-02: CREAR (CREATE)
        [Test]
        public void HU02_Crear_CaminoFeliz()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("nombre-registro")).SendKeys("Mouse Inalámbrico");
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Is.EqualTo("Registro creado exitosamente."));
            test.Pass("Registro creado correctamente.");
        }

        [Test]
        public void HU02_Crear_PruebaNegativa()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Is.EqualTo("El nombre no puede estar vacío."));
            test.Pass("El sistema impidió crear un registro vacío.");
        }

        [Test]
        public void HU02_Crear_PruebaLimites()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("nombre-registro")).SendKeys(new string('x', 55));
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Does.Contain("Máximo 50 caracteres"));
            test.Pass("El sistema validó el límite de caracteres al crear.");
        }

        // HU-03: LEER / BUSCAR (READ)
        [Test]
        public void HU03_Leer_CaminoFeliz()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("buscar-registro")).SendKeys("Teclado");

            Assert.That(driver.FindElement(By.Id("item-0")).Text, Does.Contain("Teclado"));
            test.Pass("Filtro de búsqueda mostró el registro coincidente.");
        }

        [Test]
        public void HU03_Leer_PruebaNegativa()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("buscar-registro")).SendKeys("ProductoInexistente999");

            var filas = driver.FindElements(By.CssSelector("#tabla-body tr"));
            Assert.That(filas.Count, Is.EqualTo(0));
            test.Pass("La tabla no mostró resultados para una búsqueda inexistente.");
        }

        [Test]
        public void HU03_Leer_PruebaLimites()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("buscar-registro")).SendKeys(new string('z', 55));

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Does.Contain("excede el límite de 50 caracteres"));
            test.Pass("El buscador validó el límite máximo de caracteres.");
        }

        // HU-04: ACTUALIZAR (UPDATE)
        [Test]
        public void HU04_Actualizar_CaminoFeliz()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-edit-0")).Click();
            var campo = driver.FindElement(By.Id("nombre-registro"));
            campo.Clear();
            campo.SendKeys("Teclado Editado");
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Is.EqualTo("Registro actualizado exitosamente."));
            test.Pass("Registro actualizado correctamente.");
        }

        [Test]
        public void HU04_Actualizar_PruebaNegativa()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-edit-0")).Click();
            driver.FindElement(By.Id("nombre-registro")).Clear();
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Is.EqualTo("El nombre no puede estar vacío."));
            test.Pass("El sistema impidió actualizar con un nombre vacío.");
        }

        [Test]
        public void HU04_Actualizar_PruebaLimites()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-edit-0")).Click();
            var campo = driver.FindElement(By.Id("nombre-registro"));
            campo.Clear();
            campo.SendKeys(new string('m', 55));
            driver.FindElement(By.Id("btn-guardar")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Does.Contain("Máximo 50 caracteres"));
            test.Pass("El sistema bloqueó la actualización por exceder 50 caracteres.");
        }

        // HU-05: ELIMINAR (DELETE)
        [Test]
        public void HU05_Eliminar_CaminoFeliz()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-del-0")).Click();

            string mensaje = driver.FindElement(By.Id("msg-crud")).Text;
            Assert.That(mensaje, Is.EqualTo("Registro eliminado exitosamente."));
            test.Pass("Registro eliminado correctamente.");
        }

        [Test]
        public void HU05_Eliminar_PruebaNegativa()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-del-0")).Click();

            var botonesEliminar = driver.FindElements(By.Id("btn-del-0"));
            Assert.That(botonesEliminar.Count, Is.EqualTo(0));
            test.Pass("No quedan botones de eliminar disponibles tras vaciar la lista.");
        }

        [Test]
        public void HU05_Eliminar_PruebaLimites()
        {
            IniciarSesionValida();
            driver.FindElement(By.Id("btn-del-0")).Click();

            var filas = driver.FindElements(By.CssSelector("#tabla-body tr"));
            Assert.That(filas.Count, Is.EqualTo(0));
            test.Pass("La tabla manejó correctamente el límite inferior (0 registros).");
        }

        [TearDown]
        public void CerrarYCapturar()
        {
            string carpetaCapturas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Capturas");
            Directory.CreateDirectory(carpetaCapturas);

            string nombreArchivo = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:HHmmss}.png";
            string rutaCaptura = Path.Combine(carpetaCapturas, nombreArchivo);

            Screenshot ss = ((ITakesScreenshot)driver).GetScreenshot();
            ss.SaveAsFile(rutaCaptura);

            test.AddScreenCaptureFromPath(rutaCaptura);

            driver.Quit();
            driver.Dispose();
        }

        [OneTimeTearDown]
        public void GuardarReporte()
        {
            extent.Flush();
        }
    }
}
