using Microsoft.AspNetCore.Mvc;
using WebActivity1.Models;

namespace WebActivity1.Controllers
{
    
    public class DetailsController : Controller
    {
        public static DetailsList _detailsList;
        public IActionResult Index()
        {

            SeedData();
            return View(_detailsList);
        }

       

        public IActionResult ScholasticDetails()
        {
            SeedData();
            return View(_detailsList);
        }

        public void SeedData()
        {
            var personalDetails = new List<PersonalDetails>
                {
                    new PersonalDetails
                    {
                        LastName = "Balaguer",
                        FirstName = "Charles Bernard",
                        MiddleInitial = "B.",
                        BirthDate = new DateTime(2004, 04, 15),
                        Address = "Sitio Wawa Brgy. San Rafael, Rodriguez, Rizal"
                    },

                    new PersonalDetails
                    {
                        LastName = "Gerente",
                        FirstName = "Ralph Joed",
                        MiddleInitial = "N.",
                        BirthDate = new DateTime(1992, 2, 2),
                        Address = "Brgy. San Isidro, Rodriguez, Rizal"
                    }
                };

            var scholasticDetails = new List<ScholasticDetails>
                {
                    new ScholasticDetails
                    {
                        FirstName = "Knives Benedict",
                        Primary = "Southville - 8C Elementary School",
                        Secondary = "Southvill - 8C National High School",
                        Tertiary = "Colegio de Montalban",
                        Year = 2012
                    },
                    new ScholasticDetails
                    {
                        FirstName = "Reca Mae",
                        Primary = "Shelbyville Elementary",
                        Secondary = "Shelbyville High",
                        Tertiary = "Shelbyville University",
                        Year = 2014
                    }
                };

            _detailsList = new DetailsList
            {
                PersonalDetails = personalDetails,
                ScholasticDetails = scholasticDetails
            };
        }


     
    }


}
