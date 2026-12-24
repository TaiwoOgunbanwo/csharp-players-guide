// This is my first comment in C#

// Part 1- The Basics
// String and Literals
//A string is just text, and a literal is any hardcoded value that is hardcoded directly into your source code.


Console.WriteLine("Hello, World!"); 
// Console is a class and WriteLine() is a method that is a member of the Console class.
// The dot operator (.) or member access operator allows you to access/refer to different code elements within the hierarchical organisation.
// Methods can take data as arguments; in this case, the string "Hello, World!"
// Not all methods need data passed through them, and some methods may need multiple pieces of data passed through
// Classes can refer to methods, but methods can't refer to classes. You can't use WriteLine on its own. It must have Console preceding it.
// Slight nuance, however: if you add using static System.Console to the beginning of your file, then you could actually use WriteLine(); on its own.

System.Console.WriteLine("GoodBye, Friend");
// Console is also part of a container called System, which is a namespace. 
// Namespaces are code organisation tools.
/*
   Here is a longer comment 
   Where you can write multiple lines without using //
*/
Console.WriteLine("This entire line is a statement");
// The semicolon indicates the end of the statement.
/* A statement is a clear instruction given to a computer so it can understand what you intend for it to do. In this case,
   call the Console class and ask it to run its WriteLine() method with the data passed through as an argument in its parentheses.
*/

// Challenge - 50 XP - Change statement to say anything other than "Hello, World!"
Console.WriteLine("Where have you taken me to?!");

// You can run multiple statements at a time. Line by line
Console.WriteLine("This world appears... unfamiliar.");
Console.WriteLine("I'll figure out why I have been brought here.");
Console.WriteLine("Whoever is behind this must be stopped!");

// Challenge - 50 XP - Five statements to Ritlin
Console.WriteLine("Who and what is the uncoded one??");
Console.WriteLine("How can I defeat this being?");
Console.WriteLine("I must become a master programmer!");
Console.WriteLine("I'll do that by travelling this land and honing my skills");
Console.WriteLine("Will you join me in this journey?");

// How many statements can a program contain?
// Answer: A program can contain as many statements as memory allows.
// There is no arbitrary limit to how many statements; you are just bound to constraints such as memory, disk space and low-level CLR/metadata limits

// Expressions -> code that the program processes or evaluates to determine a value
Console.WriteLine(4 + 8);
Console.WriteLine("Hi, " + "Taiwo");
Console.WriteLine("O" + "g" + "u" + "n" + "b" + "a" + "n" + "w" + "o");

// A variable is a container for data.
// Can be reused across the program
// The contents within a variable can vary across a program

// Declaring a variable
string name;
// Assigning a variable
name = "Kehinde";
// Complete expression
Console.WriteLine("Hello, " + name);
// String interpolation - looks cleaner
Console.WriteLine($"Hello, {name}");
// Write() functions like WriteLine() but does not have an escape character at the end, meaning all text will be on the same line and will not move on to the next unless you use an escape character (/n)
Console.Write("What is your last name? ");
// ReadLine() method allows users to input their own values until they press Enter
string lastName = Console.ReadLine();
Console.WriteLine($"Your full name is {name + " " + lastName}"); // You can also write expressions within the curly braces in string interpolations. 

// Challenge - Consolas and Telim - 50 XP
Console.WriteLine("Bread is ready.");
Console.Write("Who is the bread for? ");
string civilianName = Console.ReadLine();
Console.WriteLine($"Noted: {civilianName} got bread.");

