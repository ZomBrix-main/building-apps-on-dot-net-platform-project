using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt
{
    internal class FileOper
    {
        public static int loadCSV(string fileName, int field)
        {
            string[] lines = System.IO.File.ReadAllLines(fileName);
            string[] x = new string[4];
            int data = 0;
            x = lines[1].Split(',');

            if (field == 0)
            {
                data = Convert.ToInt32(x[0]);
            } 
            else if (field == 1)
            {
                data = Convert.ToInt32(x[1]);
            }
            else if (field == 2)
            {
                data = Convert.ToInt32(x[2]);
            }
            else if (field == 3)
            {
                data = Convert.ToInt32(x[3]);
            }


            return data;
        }

        public static void safeCSV(string fileName, int field, int value)
        {
            string[] lines = System.IO.File.ReadAllLines(fileName);
            string[] x = new string[4];
            string[] data = new string[4];
            x = lines[1].Split(',');

            if (field == 0)
            {
                data[1] = x[1];
                data[2] = x[2];
                data[3] = x[3];
                data[0] = value.ToString();

                lines[1] = string.Join(",", data);
            }
            else if (field == 1)
            {
                data[0] = x[0];
                data[2] = x[2];
                data[3] = x[3];
                data[1] = value.ToString();

                lines[1] = string.Join(",", data);
            }
            else if (field == 2)
            {
                data[0] = x[0];
                data[1] = x[1];
                data[3] = x[3];
                data[2] = value.ToString();

                lines[1] = string.Join(",", data);
            }
            else if (field == 3)
            {
                data[0] = x[0];
                data[1] = x[1];
                data[2] = x[2];
                data[3] = value.ToString();

                lines[1] = string.Join(",", data);
            }

            System.IO.File.WriteAllLines(fileName, lines);
        }
    }
}
