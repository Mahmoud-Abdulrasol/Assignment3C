// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Text;
internal class Program
{
    private static void Main(string[] args)
    {
        /*#region QuesTion 1
                var watch1 = Stopwatch.StartNew();
                string productList = "";
                for (int i = 1; i <= 5000; i++)
                {
                    productList += "PROD-" + i + ",";
                }
                watch1.Stop();
                //A-->using a huge space of memory --Slow running and much Copies

                var watch2=Stopwatch.StartNew();
                StringBuilder productlist = new StringBuilder();
                for (int i = 0; i <= 5000; i++)
                {
                    productlist.Append("PROD-" + i + " ");

                }
                var result = productlist.ToString();
                watch2.Stop();
                Console.WriteLine($"String: {watch1.ElapsedMilliseconds}");
                Console.WriteLine($"StringBuilder:{watch2.ElapsedMilliseconds}");
                #endregion*/
        #region Question2
        // Get data from user
        /*int Age;
                int Day;
                Console.Write("Enter Your Age:");
             Age=int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Your Day Of week 1--7  Saturday as 6 friday as 7:");
                Day=int.Parse(Console.ReadLine());
                Console.WriteLine("Do you have ID Student? (yes/no)");

                String Input = Console.ReadLine();
                bool Student = Input == "yes";
                ///////////////////////////////////
                //Price And Store data
                double price = 0;
                string breakdown = "";
                if (Age < 5)
                {
                    price = 0;

                    breakdown = "Price Is Free for child under 5 Age ";

                }
                else if (Age <= 12)
                {
                    price = 30;
                    breakdown = "Price For 12 or lower is :30 LE";


                }
                else if(Age <= 59)
                {
                    price = 50;
                    breakdown = "Price for Adult to 59 or lower is :50LE";
                }
                else  
                {
                    price = 25;
                    breakdown = "For Old price is :25";
                }
                if ((Day==6 || Day==7) && price>0)
                {
                    price += 10;
                    breakdown = "Add 10LE for Weekend Fri &Sat ";
                }
                if (price>0&&Student)
                {
                    double discount = price * 0.2;
                    price -=  discount;
                    breakdown = "Discount (20%)For Student";
                }
                Console.WriteLine(breakdown);
                Console.WriteLine($"FinalPrice is: {price} LE");*/

        #endregion
        #region Question3-->Switch
        /* string fileExtension = ".pdf";
         string fileType= fileExtension switch
         {
             ".pdf"=>"PDF Decoment",
             ".docx" or "Doc"=>"Word Decoment",
             ".xlxs" or "xls"=>"ExcelSpreadSheet",
             ".jpg" or ".Png" or "Gif"=>"ImageFile",
            _ => "Unknown file"



         };
         Console.WriteLine(fileType);*/
        /*switch (fileExtension)
        {
            case ".pdf":
                fileType = "pdf Decoment";

           break;
            case ".docx" or "doc":
                fileType = "Word Decoment";
                break;
            case ".xlxs" or ".xls":
                fileType = "Excel Spreadsheet";
                break;
            case ".jpg" or ".png" or ".gif":
                fileType = "ImageFile";
                break;
            default:
                Console.WriteLine("Unknown file type");
                break;
        }*/
        ////////////////////////////////////////////////////////

        #endregion
        #region Question4
        /*   int temperature = 35;
           string weatherAdvice;
           temperature < 0 ? weatherAdvice = "Freezing Stay indoors" : temperature < 15 ? weatherAdvice = "Cold Wear a jacket" : temperature < 25 ? weatherAdvice = "Pleasant weather"
               : temperature < 35 ? weatherAdvice = "warm Stay hydrated" : weatherAdvice = "HOT Avoid sun"
               //->bad for readbality and i prefer if else or switch
        */
        #endregion
        #region Question5 
        int trycount = 0;
        bool Valid=true;
        do
        {
            Console.WriteLine("Enter YourPass:");
            string password = Console.ReadLine();
            trycount++;
            foreach (char c in password)
            {
               
            }
            if (trycount==5)
            {
                Console.WriteLine("Account is locked");
                return;
            }
            else
            {
                Console.WriteLine("Password Accepted");
            }
        }
        while (Valid);
        // 
        #endregion
        #region Question 6
        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
        /* for (int i = 0; i <scores.Length; i++)
         {
             if (scores[i]<50)
             {
                 Console.WriteLine(scores[i]);

             }
         }*/
        /*   for (int i = 0; i <scores.Length; i++)
           {
               if (scores[i]>90)
               {
                   Console.WriteLine(scores[i]);
                   break;
               }
           }*/
        /*  int sum = 0;
          int count = 0;
          for (int i = 0; i < scores.Length; i++)
          {
              if (scores[i]>=40)
              {
                  sum += scores[i];
                  count++;
              }
          }
                 if (count > 0) { 

                     double avg=(double)sum/count;
              Console.WriteLine($"AVG : {avg}");
                   }
          else
          {
              Console.WriteLine("Invaild Data");
          }*/

      /*  int a = 0, b = 0, c = 0, d = 0, f = 0;
        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i]>=90)
            {
               
                a++;
            }
            else if (scores[i]>=80)
            {
               ;
                b++;
            }
            else if (scores[i]>=70)
            {
              
                c++;
            }
            else if (scores[i]>=60)
            {
              
                d++;
            }
            else
            {
               
                f++;
            }
        }
        Console.WriteLine($"Excellecnt={a}");
        Console.WriteLine($"VeryGood={b}");
        Console.WriteLine($"Mid={c}");
        Console.WriteLine($"Bad={d}");
        Console.WriteLine($"Failed={f}");



        */
        #endregion
    }
}