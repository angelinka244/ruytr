namespace ClassLibrary3
{
    public class Class1
    {
        public List<double> Results = new List<double>();
        
        public double C_F(double a)
        {
            double result = (a * 1.8) + 32;
            Results.Add(result);
            return result;
        }
        public double F_C(double a)
        {
            double result = (a - 32) / 1.8;
            Results.Add(result);
            return Math.Round(result);
        }
        public double M_A(double a)
        {
            double result = a * 1.4;
            Results.Add(result);
            return result;
        }
        public double A_M(double a)
        {
            double result = a * 0.71;
            Results.Add(result);
            return Math.Round(result);
        }
        public double KG_Fun(double a)
        {
            double result = a * 2.2;
            Results.Add(result);
            return result;
        }
        public double Fun_Kg(double a)
        {
            double result = a * 0.45;
            Results.Add(result);
            return result;
        }
        public void ClearHistory()
        {
            Results.Clear();
        }
        public List<double> GetHistory()
        {
            return new List<double>(Results);
        }

    }
}
