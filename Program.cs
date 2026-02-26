// See https://aka.ms/new-console-template for more information
/*
 * LEVEL 3 - Hello World: Your First Program
 */
// // *CHALLENGE* Hello World
// Console.WriteLine("Hello, World!");

// // *CHALLENGE* What Comes Next
// Console.WriteLine("Hello, Different!");

// // *CHALLENGE* The Makings of a Programmer
// Console.WriteLine("Hello, World!");
// Console.WriteLine("My name is Joshua Engebretson.");
// Console.WriteLine("I'm building out my first C# project.");
// Console.WriteLine("Here is a 4th line.");
// Console.WriteLine("Here is a 5th line.");
// Console.WriteLine("A C# project can contain infinite (within reason) amount of statements.");

// // *CHALLENGE* Consolas and Temim
// Console.WriteLine("Bread is ready.");
// Console.WriteLine("Who is the bread for?");
// string name = Console.ReadLine();
// Console.WriteLine(name + " got bread");

/*
 * LEVEL 4 - Comments
 */
// // *CHALLENGE* The Thing Namer 3000
// Console.WriteLine("What kind of thing are we talking about?");
// string noun = Console.ReadLine(); /* The name of what we are talking about, noun */ 
// Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
// string adjective = Console.ReadLine(); // Description of the noun "object"
// string suffix = "of Doom"; // ending description of the noun "object" / suffix
// string version = "3000"; // version number
// Console.WriteLine("The " + adjective + " " + noun + " " + suffix + " " + version + "!");
// // Aside from comments, what else could you do to make this code more understandable?
// //  - Use better variable names!

/*
 * LEVEL 6 - The C# Type System
 */
// // *CHALLENGE* The Variable Shop
// // Integer types
// sbyte minSByte = -128;
// sbyte maxSByte = 127;
// byte minByte = 0; // bytes are unsigned by default, use sbyte if needs to be negative
// byte maxByte = 255;
// short minShort = -32_768;
// short maxShort = 32767;
// int minInt = -2_147_483_648;
// int maxInt = 2_147_483_647;
// long minLong = -9_223_372_036_854_775_808;
// long maxLong = 9_223_372_036_854_775_807;
// // min unsigned types is 0, unsigned allows to double the max range due to not needing to accommodate negative numbers
// ushort maxUShort = 65535;
// uint maxUInt = 4_294_967_295;
// ulong maxULong = 18_446_744_073_709_551_615;
// //Text
// char aLetter = 'a';
// string message = "Message";
// // Floating-point types, double is the default
// float sevenDigitsOfPrecision = 12.34567f; // have to append f for float to use
// double fifteenToSixteenDigitsOfPrecision = 15;
// decimal twentyEightToTwentyNineDigitsOfPrecision = 15.123m; // have to append m for monetary to use
// // Boolean
// bool isJoshuaAnAdult = true;
// bool isJoshuaAChild = false;
//
// Console.WriteLine("The Variable Shop\n"+
//                   $"minByte: {minByte}," +
//                   $"minSByte: {minSByte},\n" +
//                   $"minShort: {minShort},\n" +
//                   $"minInt: {minInt},\n" +
//                   $"minLong: {minLong},\n" +
//                   $"maxUShort: {maxUShort},\n" +
//                   $"maxUInt: {maxUInt},\n" +
//                   $"maxULong: {maxULong},\n" +
//                   $"char aLetter={aLetter},\n" +
//                   $"string message: {message},\n" +
//                   $"float: {sevenDigitsOfPrecision},\n" +
//                   $"double: {fifteenToSixteenDigitsOfPrecision},\n" +
//                   $"decimal: {twentyEightToTwentyNineDigitsOfPrecision},\n" +
//                   $"bool: {isJoshuaAChild}");
//
// // *CHALLENGE* The Variable Shop Returns
// minByte = maxByte;
// minSByte = maxSByte;
// minShort = maxShort;
// minInt = maxInt;
// minLong = maxLong;
// maxUShort = 0;
// maxUInt = 0;
// maxULong = 0;
// aLetter = 'A';
// message = "A Different Message";
// sevenDigitsOfPrecision = 123.45f;
// fifteenToSixteenDigitsOfPrecision = 123.45;
// twentyEightToTwentyNineDigitsOfPrecision = 123.45m;
// isJoshuaAChild = isJoshuaAnAdult;
//     
// Console.WriteLine("\n\nThe Variable Shop Returns\n"+
//                   $"minByte: {minByte}," +
//                   $"minSByte: {minSByte},\n" +
//                   $"minShort: {minShort},\n" +
//                   $"minInt: {minInt},\n" +
//                   $"minLong: {minLong},\n" +
//                   $"maxUShort: {maxUShort},\n" +
//                   $"maxUInt: {maxUInt},\n" +
//                   $"maxULong: {maxULong},\n" +
//                   $"char aLetter={aLetter},\n" +
//                   $"string message: {message},\n" +
//                   $"float: {sevenDigitsOfPrecision},\n" +
//                   $"double: {fifteenToSixteenDigitsOfPrecision},\n" +
//                   $"decimal: {twentyEightToTwentyNineDigitsOfPrecision},\n" +
//                   $"bool: {isJoshuaAChild}");

/*
 * LEVEL 7 - Math
 */
// // *CHALLENGE* The Triangle Farmer
// Console.WriteLine("How big is the base of the triangle?");
// float triangleBase = Convert.ToSingle(Console.ReadLine());
// Console.WriteLine("How much is the height of the triangle?");
// float triangleHeight = Convert.ToSingle(Console.ReadLine());
// float triangleArea = triangleBase * triangleHeight / 2;
// Console.WriteLine($"Based on those values, the area is {triangleArea}");

// // *CHALLENGE* The Four Sisters and the Duckbear
// Console.WriteLine("How many chocolate eggs were collected today?");
// int chocolateEggs = Convert.ToInt32(Console.ReadLine());
// int numberOfSisters = 4;
// int eggsPerSister = chocolateEggs / numberOfSisters;
// int eggsForDuckbear = chocolateEggs % numberOfSisters;
// Console.WriteLine(
//     $"Each of the {numberOfSisters} sister(s) gets {eggsPerSister}, and the duckbear gets {eggsForDuckbear} eggs.");
// // 3 egg values where duckbear gets more than the sisters = 1, 3, 7

// // *CHALLENGE* The Dominion of Kings
// Console.WriteLine("How many provinces do you have?");
// var provincesCount = int.Parse(Console.ReadLine());
// int provincePoints = 6 * provincesCount;
// Console.WriteLine("How many duchies do you have?");
// var duchiesCount = int.Parse(Console.ReadLine());
// int duchyPoints = 3 * duchiesCount;
// Console.WriteLine("How many estates do you have?");
// int estatesCount = int.Parse(Console.ReadLine());
// int totalDominionPoints = provincePoints + duchyPoints + estatesCount;
// Console.WriteLine($"Your total dominion points: {totalDominionPoints}");

// *CHALLENGE* The 
