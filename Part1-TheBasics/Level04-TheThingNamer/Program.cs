// Comments 

/* Challenge - 100 XP:
 The Thing Namer 3000
*/

Console.WriteLine("What kind of thing are we talking about?");
/* The string a and string b variables store Console.ReadLine()
   that allows for user input until they press Enter. 
   Whatever the user types is stored in the string a and b variables.
 */
string a = Console.ReadLine();
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
string b = Console.ReadLine();
// The variables string c and d have hardcoded string literals assigned to them 
string c = "of Doom".ToUpper(); 
string d = "3000";
Console.WriteLine($"The {b} {a} {c} {d}!");

// To make this program more readable, we could simply change the variable names.