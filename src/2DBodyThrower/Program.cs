using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

namespace CelestialBodyThing
{
	public class Program
	{
		public static void Main(string[] args)
		{
			//------------------------Introduction------------------------//
			Console.WriteLine("Hiiiii so just press enter to start this stupid program");
			Console.ReadLine();

			Console.WriteLine("Please enter your  body's radius in meters and press enter when done: ");
			decimal BodyRadius = Convert.ToDecimal(Console.ReadLine());

			Console.WriteLine("Enter the density of your  body in kg/m and press enter when done:");
			decimal BodyDensity = Convert.ToDecimal(Console.ReadLine());

			Console.WriteLine("Please enter your second body's radius in meters and press enter when done: ");
			decimal Body2Radius = Convert.ToDecimal(Console.ReadLine());

			Console.WriteLine("Enter the density of your second body in kg/m and press enter when done:");
			decimal Body2Density = Convert.ToDecimal(Console.ReadLine());

			//------------------------space position------------------------//
			Console.WriteLine("Enter where the main object is on the coordinate plane. Each unit is 1 meter.");

			Console.WriteLine("Enter your X value");
			double x = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Enter your Y value");
			double y = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine($"Starting position: {x}, {y}");

			Console.WriteLine("Enter how fast the main object is moving on it's x and y axis");

			Console.WriteLine("Enter your X value");
			double vx = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Enter your Y value");
			double vy = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine($"Starting Velocity: {vx}, {vy}");


			Console.WriteLine("Enter where the second object is on the coordinate plane. Each unit is 1 meter.");

			Console.WriteLine("Enter your X value");
			double x2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Enter your Y value");
			double y2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine($"Starting position: {x2}, {y2}");

			Console.WriteLine("Enter how fast the second object is moving on it's x and y axis");

			Console.WriteLine("Enter your X value");
			double vx2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine("Enter your Y value");
			double vy2 = Convert.ToDouble(Console.ReadLine());

			Console.WriteLine($"Second Object starting velocity: {vx2}, {vy2}");

			//------------------------Establishing extra variables------------------------//
			decimal BodyVolume;
			decimal Body2Volume;
			decimal pi = 3.141592m;
			double BodyMass;
			double Body2Mass;
			double gravitationConstant = 0.0000000000667384;
			double BodyGravity;
			double Body2Gravity;
			int i = 0;
			int dayNumber = 0; 


			//initialize variables	//test variables for the sun
			//BodyRadius = 695700000; //in meters
			//BodyDensity = 1408;


			//------------------------doing some math------------------------//
			BodyVolume = 4m / 3m * pi * (BodyRadius * BodyRadius * BodyRadius);
			double BodyDensityDouble = Decimal.ToDouble(BodyDensity);
			double BodyVolumeDouble = Decimal.ToDouble(BodyVolume);
			double BodyRadiusDouble = Decimal.ToDouble(BodyRadius);
			BodyMass = BodyDensityDouble * BodyVolumeDouble;
			BodyGravity = ((gravitationConstant * BodyMass)/(BodyRadiusDouble * BodyRadiusDouble))/ 9.8;
			//math out body 2
			Body2Volume = 4m / 3m * pi * (Body2Radius * Body2Radius * Body2Radius);
			double Body2DensityDouble = Decimal.ToDouble(Body2Density);
			double Body2VolumeDouble = Decimal.ToDouble(Body2Volume);
			double Body2RadiusDouble = Decimal.ToDouble(Body2Radius);
			Body2Mass = Body2DensityDouble * Body2VolumeDouble;
			Body2Gravity = ((gravitationConstant * Body2Mass)/(Body2RadiusDouble * Body2RadiusDouble))/ 9.8;

			//debug and output
			Console.WriteLine($"Radius: {BodyRadius}"); 
			Console.WriteLine($"Volume: {BodyVolume}");
			Console.WriteLine($"Mass: {BodyMass}");
			Console.WriteLine($"Gravity in Gees: {BodyGravity}");

			Console.WriteLine($"Radius: {Body2Radius}"); 
			Console.WriteLine($"Volume: {Body2Volume}");
			Console.WriteLine($"Mass: {Body2Mass}");
			Console.WriteLine($"Gravity in Gees: {Body2Gravity}");


			//------------------------space physics------------------------//

			while (i < 15) 
			{
				dayNumber++;
				i++;
				double ivx = vx * i;
				double ivy = vy * i;
				Console.WriteLine($"Day{dayNumber}: {x + ivx}, {y + ivy}");
				double ivx2 = vx2 * i;
				double ivy2 = vy2 * i;
				Console.WriteLine($"Body 2 Day{dayNumber}: {x2 + ivx2}, {y2 + ivy2}");
				Console.WriteLine("");
			}

			//------------------------debug garbage------------------------//
				// earth mean radius in meters = 6378100
				// earth density in kg/m = 5514
				//
				//moon radius in meters = 1737400
				//moon density in kg/m = 3344
				//moon semi major axis in meters = 384399000
		}
	}
}

//todo 
// find why the moon doesn't have correct gravity  COMPLETEd. You fucking idiot you put body1 radius into the equation for body 2's calculations. dumbass
// add two body interactions