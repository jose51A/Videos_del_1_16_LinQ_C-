using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp_Linq
{
    public class LinqQueries
    {
        private List<Book> librosCollection = new List<Book>();

        public LinqQueries()
        { 
            using(StreamReader reader = new StreamReader("books.json"))
            {
                string json = reader.ReadToEnd();
                this.librosCollection = System.Text.Json.JsonSerializer.Deserialize<List<Book>>(json, new System.Text.Json.JsonSerializerOptions() {PropertyNameCaseInsensitive = true});

            }
        }
        public IEnumerable<Book> TodaLaColeccion()
        {
            return librosCollection;
        }

        // Retos Usando WHERE
        // Funciones con uso de Where
        public IEnumerable<Book> LibrosDespuesDel2000()
        {
            //extension method
            //  return librosCollection.Where(p => p.PublishedDate.Year > 2000);

            //Query expression
            return from l in librosCollection where l.PublishedDate.Year > 2000 select l;

        }

        public IEnumerable<Book> LibrosMas250Paginas()
        {
            // extension method
            //return librosCollection.Where(p => p.PageCount > 250 && p.Title.Contains(" in Action"));

            // Query expression
            return from l in librosCollection where l.PageCount > 250 && l.Title.Contains(" in Action") select l;

        }

        //Reto operador ALL
        public bool TodosLosLibrosTienenStatus()
        {
            return librosCollection.All(p => p.Status != string.Empty);
        }

        //Reto operador ANY
        public bool AlgunLibroPublicadoEn2005()
        {
            //Expression method
            return librosCollection.Any(p => p.PublishedDate.Year == 2005);
        }


        //Reto operador CONTAINS
        public IEnumerable<Book>CategoriaPython ()
        {

            //Extension method
            return librosCollection.Where(p => p.Categories.Contains("Python"));

        }

        //Reto operador ORDER BY
        public IEnumerable<Book> LibrosdeJavaPorNombreAscendente()
        {
            return librosCollection.Where(p => p.Categories.Contains("Java")).OrderBy(p => p.Title);
        }

        //Reto operador ORDER BY DESCENDING
        public IEnumerable<Book> LibrosConMasDe450PaginasEnOrdenDescendente()
        {
            return librosCollection.Where(p => p.PageCount > 450).OrderByDescending(p => p.PageCount);
        }


        //Reto operador TAKE
        public IEnumerable<Book> Los3PrimerosLibrosRecientesJava()
        {
            return librosCollection
                .Where(p => p.Categories.Contains("Java"))
                .OrderByDescending(p => p.PublishedDate)
                .Take(3);

        }


        //Reto operador SKIP
        public IEnumerable<Book> TercerYCuartoLibroConMasDe400Paginas()
        {

            return librosCollection.Where(p => p.PageCount > 400).Skip(2).Take(2);
        }


        //Reto operador selección dinamica
        public IEnumerable<Item> TresPrimerosLibrosDeLaColeccion()
        {
            return librosCollection
                .Take(3)
                .Select(p => new Item {Title =p.Title, PageCount = p.PageCount});
        }


    }
}
