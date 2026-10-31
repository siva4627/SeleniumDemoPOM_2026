using MathNet.Numerics.LinearAlgebra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Selenium_POM_2026.Models
{
    public class LoginTestData
    {
        public LoginData ValidLogin {  get; set; }
        public LoginData InvalidLogin { get; set; }
    }
}
