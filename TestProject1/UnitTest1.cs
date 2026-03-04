using ClassLibrary3;
namespace TestProject1
{
    public class UnitTest1
    {
        [Fact]
        public void C_F()
        {
            double a = 1;
            Class1 class1 = new Class1();
             double result = class1.C_F(a);
            Assert.Equal(33.8, result);
        }
        [Fact]
        public void F_C()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.F_C(a);
            Assert.Equal(-17, result);
        }
        [Fact]
        public void M_A()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.A_M(a);
            Assert.Equal(1, result);
        }
        [Fact]
        public void A_M()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.A_M(a);
            Assert.Equal(1, result);
        }
        [Fact]
        public void KG_Fun()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.KG_Fun(a);
            Assert.Equal(2.2, result);
        }
        [Fact]
        public void Fun_Kg()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.Fun_Kg(a);
            Assert.Equal(0.45, result);
        }
        [Fact]
        public void History_is_empty_by_default()
        {
            Class1 class1 = new Class1();
            Assert.Empty(class1.Results);
        }
        [Fact]
        public void History_is_correct()
        {
            double a = 1;
            Class1 class1 = new Class1();
            double result = class1.C_F(a);
            Assert.Contains(33.8, class1.Results);
        }

    }
}