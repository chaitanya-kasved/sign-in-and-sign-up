using System;
namespace SignIn
{
	class Code
	{
		static void Main(string[] args)
		{
			string pass1 = null;
			string pass2 = null;
			string email1 = null;
			string email2 = null;
			Console.WriteLine("Press 1 For Sign In : \nPress 2 For Sign Up : ");
			int num = Convert.ToInt32(Console.ReadLine());
			switch(num)
			{
				case 1:
					Console.Write("Enter Your Email : ");
					email2 = Console.ReadLine();
					Console.Write("Enter Your Pass : ");
					pass2 = Console.ReadLine();
					while(email1 != email2 || pass1 != pass2)
					{
						Console.WriteLine("Incorrect Information.\nTry Again !");
						Console.Write("Enter Your Email : ");
						email2 = Console.ReadLine();
						Console.Write("Enter Your Pass : ");
						pass2 = Console.ReadLine();
					}
					Console.WriteLine("Logged In Successfully!");
					break;
				case 2:
					Console.Write("Enter Your Email : ");
					email1 = Console.ReadLine();
					Console.Write("Enter Your Pass : ");
					pass1 = Console.ReadLine();
					Console.WriteLine("Account Created Successfully.\nPlease Log In.");
					Console.Write("Enter Your Email : ");
					email2 = Console.ReadLine();
					Console.Write("Enter Your Pass : ");
					pass2 = Console.ReadLine();
					while(email1 != email2 || pass1 != pass2)
					{
						Console.WriteLine("Incorrect Information.\nTry Again !");
						Console.Write("Enter Your Email : ");
						email2 = Console.ReadLine();
						Console.Write("Enter Your Pass : ");
						pass2 = Console.ReadLine();
					}
					Console.WriteLine("Logged In Successfully!");
					break;
				default:
					Console.WriteLine("Something Went Wrong!");
					break;
			}
		}
	}
}
