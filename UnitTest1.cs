using Microsoft.VisualStudio.TestTools.UnitTesting;
using komfort;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace komfort.Tests
{
    [TestClass]
    public class KomfortAllTests
    {
        private List<Product> mockProducts;

        [TestInitialize]
        public void SetUp()
        {
            mockProducts = new List<Product>()
            {
                new Product() { Наименование = "Шкаф" },
                new Product() { Наименование = "Комод" },
                new Product() { Наименование = "Стол" }
            };
        }

        //UNIT TEST 1
        [TestMethod]
        public void CalculateRawMaterial_InvalidProductType_ReturnsMinusOne()
        {
            // ARRANGE
            int invalidProductTypeId = 999;

            // ACT
            int result = RawMaterialCalculator.CalculateRawMaterial(invalidProductTypeId, 1, 5, 1, 1);

            // ASSERT
            Assert.AreEqual(-1, result);
        }


        // UNIT TEST 2
        [TestMethod]
        public void CaptchaGenerator_CodeLengthIsCorrect()
        {
            // ARRANGE
            int length = 4;

            // ACT
            var captcha = CaptchaGenerator.Generate(length);

            // ASSERT
            Assert.AreEqual(length, captcha.Code.Length);
        }

        //UNIT TEST 3
        [TestMethod]
        public void CaptchaGenerator_ImageIsNotNull()
        {
            // ACT
            var captcha = CaptchaGenerator.Generate();

            // ASSERT
            Assert.IsNotNull(captcha.Image);
            Assert.IsInstanceOfType(captcha.Image, typeof(Bitmap));
        }

        //UNIT TEST 4
        [TestMethod]
        public void ConnectionString_IsNotEmpty()
        {
            // ACT
            string conn = DataAccess.ConnectionString;

            // ASSERT
            Assert.IsFalse(string.IsNullOrWhiteSpace(conn));
        }

        //UNIT TEST 5
        [TestMethod]
        public void SortProducts_Ascending_ReturnsAlphabetical()
        {
            // ACT
            var result = mockProducts.OrderBy(p => p.Наименование).ToList();

            // ASSERT
            Assert.AreEqual("Комод", result[0].Наименование);
        }

        //UNIT TEST 6
        [TestMethod]
        public void SortProducts_Descending_ReturnsReverseAlphabetical()
        {
            // ACT
            var result = mockProducts.OrderByDescending(p => p.Наименование).ToList();

            // ASSERT
            Assert.AreEqual("Шкаф", result[0].Наименование);
        }

        //UNIT TEST 7
        [TestMethod]
        public void SearchProducts_QueryKomod_FindsOnlyKomod()
        {
            // ACT
            var result = mockProducts
                .Where(p => p.Наименование.ToLower().Contains("комод"))
                .ToList();

            // ASSERT
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Комод", result[0].Наименование);
        }

        //UNIT TEST 8
        [TestMethod]
        public void LoginForm_CorrectCredentials_LoginSuccess()
        {
            // ARRANGE
            string login = "1";
            string password = "1";

            // ACT
            var dt = DataAccess.ExecuteQuery(
                "SELECT Логин, Пароль FROM Пользователи WHERE Логин = @login",
                new Microsoft.Data.SqlClient.SqlParameter("@login", login));

            // ASSERT
            if (dt.Rows.Count > 0)
                Assert.AreEqual(password, dt.Rows[0]["Пароль"].ToString());
            else
                Assert.Inconclusive("В таблице 'Пользователи' нет пользователя с логином '1'.");
        }
    }
}
