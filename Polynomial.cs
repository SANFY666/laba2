using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba2
{
    public class Polynomial
    {
        public double[] chysla;
        public static int count = 0;

        public Polynomial()
        {
            chysla = new double[1];
            chysla[0] = 0;
            count = count + 1;
        }

        public Polynomial(int stepin, double[] koeff)
        {
            chysla = new double[stepin + 1];
            for (int i = 0; i <= stepin; i++)
            {
                chysla[i] = koeff[i];
            }
            count = count + 1;
        }

        public Polynomial(Polynomial original)
        {
            chysla = new double[original.chysla.Length];
            for (int i = 0; i < original.chysla.Length; i++)
            {
                chysla[i] = original.chysla[i];
            }
            count = count + 1;
        }

        // видалення елементу
        ~Polynomial()
        {
            count = count - 1;
        }

        // ступінь многочлена
        public int Stepin
        {
            get
            {
                return chysla.Length - 1;
            }
        }

        // обчислити значення в точці x
        public double Obchyslyty(double x)
        {
            double suma = 0;
            for (int i = 0; i < chysla.Length; i++)
            {
                suma = suma + chysla[i] * Math.Pow(x, i);
            }
            return suma;
        }

        // додати 
        public static Polynomial Dodaty(Polynomial a, Polynomial b)
        {
            int max;
            if (a.Stepin > b.Stepin)
                max = a.Stepin;
            else
                max = b.Stepin;

            double[] novi = new double[max + 1];

            for (int i = 0; i <= a.Stepin; i++)
            {
                novi[i] = novi[i] + a.chysla[i];
            }
            for (int i = 0; i <= b.Stepin; i++)
            {
                novi[i] = novi[i] + b.chysla[i];
            }

            Polynomial result = new Polynomial();
            result.chysla = novi;
            return result;
        }

        // відняти 
        public static Polynomial Vidnyaty(Polynomial a, Polynomial b)
        {
            int max;
            if (a.Stepin > b.Stepin)
                max = a.Stepin;
            else
                max = b.Stepin;

            double[] novi = new double[max + 1];

            for (int i = 0; i <= a.Stepin; i++)
            {
                novi[i] = novi[i] + a.chysla[i];
            }
            for (int i = 0; i <= b.Stepin; i++)
            {
                novi[i] = novi[i] - b.chysla[i];
            }

            Polynomial result = new Polynomial();
            result.chysla = novi;
            return result;
        }

        // помножити
        public static Polynomial Pomnozhyty(Polynomial a, Polynomial b)
        {
            int novy_stepin = a.Stepin + b.Stepin;
            double[] novi = new double[novy_stepin + 1];

            for (int i = 0; i <= a.Stepin; i++)
            {
                for (int j = 0; j <= b.Stepin; j++)
                {
                    novi[i + j] = novi[i + j] + a.chysla[i] * b.chysla[j];
                }
            }

            Polynomial result = new Polynomial();
            result.chysla = novi;
            return result;
        }

        public override string ToString()
        {
            // якщо нуль
            if (chysla.Length == 1 && chysla[0] == 0)
            {
                return "0";
            }

            string s = "";

            for (int i = chysla.Length - 1; i >= 0; i--)
            {
                // пропускаємо нулі
                if (chysla[i] == 0)
                {
                    continue;
                }

                // додаємо плюс між членами
                if (s != "" && chysla[i] > 0)
                {
                    s = s + "+";
                }

                // додаємо член
                if (i == 0)
                {
                    s = s + chysla[i];
                }
                else if (i == 1)
                {
                    s = s + chysla[i] + "x";
                }
                else
                {
                    s = s + chysla[i] + "x^" + i;
                }
            }

            return s;
        }
    }
}