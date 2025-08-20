using OOP_Session__06.Second_Project;
using OOP_Session__06.Third_Project;
using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace OOP_Session__06
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            #region First Project:
            #region 2.	Override the ToString Function to produce this output:
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());
            //Output: “Point Coordinates: (10, 10, 10)”.
            //PointX x = new PointX(10);
            //PointY y = new PointY(10, 10);
            //PointZ z = new PointZ(10, 10, 10);
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            //Console.WriteLine(z);


            #endregion
            #region 3.	Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).
            //Console.WriteLine("Enter Point1:");
            //int.TryParse(Console.ReadLine(),out int p1);
            //Console.WriteLine("Enter Point2:");
            //int.TryParse(Console.ReadLine(), out int p2);
            #endregion
            #region 4.	Try to use  ==If(P1 == P2)   Does it work properly? 
            //PointY point1 = new PointY(p1, p1);
            //Console.WriteLine($"Point1: {point1}");
            //if (p1 == p2)
            //    Console.WriteLine("Points are equal");
            //else
            //    Console.WriteLine("Points are not equal");
            #endregion
            #region 5.	Define an array of points and sort this array based on X & Y coordinates.
            //PointY[] points =
            //{
            //  new PointY(3, 4),
            //  new PointY(1, 2),
            //  new PointY(5, 6),
            //  new PointY(2, 3)
            //};
            //Array.Sort(points);
            //foreach (PointY PointY in points)
            //{
            //    Console.WriteLine(PointY);
            //}
            #endregion
            #region 6.	Implement ICloneable interface to be able to clone the object.
            //PointZ point01 = new PointZ(10, 10, 10);
            //Console.WriteLine($" Point01: {point01}");
            //PointZ point02 = new PointZ(20, 20, 20);
            //Console.WriteLine($" point01: {point02}");
            //point02 = (PointZ)point01.Clone();
            //Console.WriteLine($" Point01: {point01}");
            //Console.WriteLine($" point01: {point02}");


            #endregion
            #endregion

            #region Second Project:
            //Console.WriteLine(Maths.Add(10, 20));
            //Console.WriteLine(Maths.Subtract(20, 10));
            //Console.WriteLine(Maths.Multiply(10, 20));
            //Console.WriteLine(Maths.Divide(40, 2));
            #endregion

            #region Third Project:
            //Console.WriteLine("Enter user type (Regular / Premium / Guest): ");
            //string userType = Console.ReadLine();

            //User user;
            //if (userType.Equals("Regular", StringComparison.OrdinalIgnoreCase))
            //{
            //    user = new RegularUser("Regular Customer");
            //}
            //else if (userType.Equals("Premium", StringComparison.OrdinalIgnoreCase))
            //{
            //    user = new PremiumUser("Premium Customer");
            //}
            //else
            //{
            //    user = new GuestUser("Guest Customer");
            //}

            //Console.Write("Enter product price: ");
            //decimal price = Convert.ToDecimal(Console.ReadLine());

            //Console.Write("Enter quantity: ");
            //int quantity = Convert.ToInt32(Console.ReadLine());

            //Discount discount = user.GetDiscount();
            //decimal discountAmount = 0;

            //if (discount != null)
            //{
            //    discountAmount = discount.CalculateDiscount(price, quantity);
            //}

            //decimal totalPrice = price * quantity;
            //decimal finalPrice = totalPrice - discountAmount;

            //Console.WriteLine($"\nUser Type: {user.Name}");
            //Console.WriteLine($"Original Price: {totalPrice}");
            //Console.WriteLine($"Discount Applied: {discountAmount}");
            //Console.WriteLine($"Final Price: {finalPrice}");
            #endregion
        }
    }
}
