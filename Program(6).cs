// Nedashkivska 
Console.Clear();
string heart = "<3";
string dot = "......................................................................................................................";


Console.ForegroundColor = ConsoleColor.Green;
Console.Write($"Wie heißt du?");
string name = Console.ReadLine();
Console.WriteLine($"Hey "+ name);
Thread.Sleep(1000);
Console.WriteLine($"Ich heiße Sophia");
Thread.Sleep(1000);
Console.WriteLine($"Wie alt bist du " + name);
Thread.Sleep(1000);
string alt = Console.ReadLine();
int old = int.Parse(alt);
Thread.Sleep(1000);
Console.WriteLine($"Du bist {old} . Interessant... ich bin 14 ");
Thread.Sleep(1000);
Console.WriteLine($"Ich erzähle dir noch ein wenig was über mich...");
Thread.Sleep(1500);
Console.WriteLine(dot);
Console.WriteLine($"{"Meine Hobbies: Lesen, Klettern"} | {"Meine Favourite artists: Billie Eillish, Lana del Rey, The Neighbourhood<3"} ");
Console.WriteLine(dot);
Thread.Sleep(700);
Console.WriteLine($"Meine Top 4 Filme: Inception | Odyseey | How to lose a guy in 10 days | Star wars Episode 5");
Console.WriteLine(dot);
Thread.Sleep(700);
Console.WriteLine($"Mein Lieblingsessen: SUSHI<3");
Console.WriteLine(dot);
Thread.Sleep(700);
Console.WriteLine($"Meine Lieblingsbuchreihen : Boys of Tommen & Empyrien Series");
Console.WriteLine(dot);
Thread.Sleep(700);
Console.WriteLine($"Wie viele Geschwister habe ich?: eine kleine Schwester");
Console.WriteLine(dot);
Thread.Sleep(700);
Console.WriteLine($"Hast du gewusst das ich einen Wellensittich habe?");
Console.WriteLine(dot);
Thread.Sleep(800);
Console.WriteLine($"Fun Fact: Bin ein großer Christopher Nolan Fan... The Dark Knight war einer seiner besten Filme...");
Console.WriteLine(dot);
Thread.Sleep(2000);
Console.Write(".");
Thread.Sleep(50);
Console.Write(".");
Thread.Sleep(50);
Console.Write(".");
Thread.Sleep(50);
Console.WriteLine(heart);
Thread.Sleep(2000);


Console.WriteLine($"For Gotham City!!!                ");
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Magenta;
Console.WriteLine("        ..               ..       ");
Thread.Sleep(40);
Console.WriteLine("      ...      .  .       ...     ");
Thread.Sleep(40);
Console.WriteLine("    ....       ....        ....   ");
Thread.Sleep(40);
Console.WriteLine("   .....       ....        .....  ");
Thread.Sleep(40);
Console.WriteLine("  .......     .......     ....... ");
Thread.Sleep(40);
Console.WriteLine("  ............................... ");
Thread.Sleep(40);
Console.WriteLine(" .................................");
Thread.Sleep(40);
Console.WriteLine(" .................................");
Thread.Sleep(40);
Console.WriteLine("  ............................... ");
Thread.Sleep(40);
Console.WriteLine("  ............................... ");
Thread.Sleep(40);
Console.WriteLine("   ...   ...    ...   ...   ...   ");
Thread.Sleep(40);
Console.WriteLine("    ..    .      .     .    ..    ");
Thread.Sleep(40);
Console.WriteLine("     ..          .         ..     ");
Console.ResetColor();







List<string> text = new();

text.Add($"Hey {name}");
text.Add(dot);
text.Add($"Ich heiße Sophia");
text.Add(dot);
text.Add($"Wie alt bist du {name}");
text.Add(dot);
text.Add($"Du bist {old} . Interessant... ich bin 14 ");
text.Add(dot);
text.Add($"Ich erzähle dir noch ein wenig was über mich...");
text.Add(dot);
text.Add($"{" Meine Hobbies: Lesen, Klettern"} | {"Meine Favourite artists: Billie Eillish, Lana del Rey, The Neighbourhood<3"} ");
text.Add(dot);
text.Add($"Meine Top 4 Filme: Inception | Odyseey | How to lose a guy in 10 days | Star wars Episode 5");
text.Add(dot);
text.Add($"Mein Lieblingsessen: SUSHI<3");
text.Add(dot);
text.Add($"Meine Lieblingsbuchreihen : Boys of Tommen & Empyrien Series");
text.Add(dot);
text.Add($"Wie viele Geschwister habe ich?: eine kleine Schwester");
text.Add(dot);
text.Add($"Hast du gewusst das ich einen Wellensittich habe?");
text.Add(dot);
text.Add($"Fun Fact: Bin ein großer Christopher Nolan Fan... The Dark Knight war einer seiner besten Filme...");
text.Add($"...");
text.Add(heart);
text.Add($"For Gotham City!!!                ");
text.Add("        ..               ..       ");
text.Add("      ...      .  .       ...     ");
text.Add("    ....       ....        ....   ");
text.Add("   .....       ....        .....  ");
text.Add("  .......     .......     ....... ");
text.Add("  ............................... ");
text.Add(" .................................");
text.Add(" .................................");
text.Add("  ............................... ");
text.Add("  ............................... ");
text.Add("   ...   ...    ...   ...   ...   ");
text.Add("    ..    .      .     .    ..    ");
text.Add("     ..          .         ..     ");

File.WriteAllLines("card.txt",text);

Console.WriteLine("Die Datei wurde erfolgreich gespeichert");
