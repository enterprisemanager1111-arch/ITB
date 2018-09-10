using System;
using AspDotNetStorefrontCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            AppLogic.CreateRXRequestForm("Veterinario", "111222", "111-222-3333", "444-555-6666", "Francisco",
                "Frontline Plus", "2", "Widget", "Horse", "Previous meds"
                , "Awesome dog", "No allergies", "123 Street", "02/25/29918", "05/05/2018", "20 lb");
        }
    }
}
