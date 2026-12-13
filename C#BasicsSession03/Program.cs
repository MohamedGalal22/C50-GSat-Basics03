using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;

namespace C_BasicsSession03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            ////Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle. Print
            ////both title and upperTitle to show that title did not change.
            //string title = "clean code";
            //string upperTitle = title.ToUpper();
            //Console.WriteLine(title);
            //Console.WriteLine(upperTitle); 
            #endregion

            #region Q2
            ////Declare two separate string variables, both set to the literal "Clean Code". Use ReferenceEquals()
            ////to check if they point to the same object in memory.
            //string title1 = "Clean Code";
            //string title2 = "Clean Code";
            //bool areSame = ReferenceEquals(title1, title2);
            //Console.WriteLine(areSame); 
            #endregion

            #region Q3
            ////Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same
            ////object. Print the final result.
            //StringBuilder s = new StringBuilder();
            //s.Append("Book List");
            //s.Append(" - Updated");
            //Console.WriteLine(s.ToString()); 
            #endregion

            #region Q4
            //Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library".
            //Print the result.
            StringBuilder s = new StringBuilder();
            s.Append("Book List");
            s.Append(" - Updated");
            s.Replace("Book List", "Library");
            Console.WriteLine(s.ToString()); 
            #endregion
        }
    }
}
