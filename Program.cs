using System.Text.Json;

// deserialize mario json from file into List<Mario>
List<Character> dks = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("dk.json"))!;
// deserialize mario json from file into List<Mario>
List<Character> marios = JsonSerializer.Deserialize<List<Character>>(File.ReadAllText("mario.json"))!;
// combine all characters into 1 list
List<Character> characters = [];
characters.AddRange(dks);
characters.AddRange(marios);

// display all characters
// foreach(Character character in characters)
// {
//   Console.WriteLine(character.Display());
// }
Console.Clear();

// display first character
// Console.WriteLine(characters.First().Display());

// display the first 5 characters
// foreach(Character character in characters.Take(5))
// {
//   Console.WriteLine(character.Display());
// }

// display every character except the first 5
// foreach(Character character in characters.Skip(5))
// {
//   Console.WriteLine(character.Display());
// }

// display characters 6-10
foreach (Character character in characters.Skip(5).Take(5))
{
    // foreach(Character character in characters.Skip(5).Take(5))
    // {
    //   Console.WriteLine(character.Display());
    // }

    // display last character
    // Console.WriteLine(characters.Last().Display());

    // first year character created
    // Console.WriteLine(characters.Min(c => c.YearCreated));

    // oldest character
    // Console.WriteLine(characters.First(c => c.YearCreated == characters.Min(c => c.YearCreated)).Display());

    // are there any characters created in 1995?
    //bool Character1995 = characters.Any(c => c.YearCreated == 1995);
    //Console.WriteLine($"Are there characters created in 1995: {Character1995}");

    // how many characters were created in 1995
    Console.WriteLine($"How many? {characters.Count(c => c.YearCreated == 1995)}");


}

// which characters were created in 1995 (name & description only)
//foreach (var obj in characters.Where(c => c.YearCreated == 1995).Select(c => new { c.Name, c.Description }).OrderBy(c => c.Name))
// foreach (CharacterDTO characterDTO in characters.Where(c => c.YearCreated == 1995).Select(c => new CharacterDTO { Id = c.Id, Name = c.Name, Series = c.Series }).OrderBy(c => c.Name))
// {
//     // which characters were created in 1995
//     //Console.WriteLine(character.Display());
//     //Name Only
//     //Console.WriteLine(character.Name);
//     //Console.WriteLine($"{obj.Name} - {obj.Description}");
//     Console.WriteLine(characterDTO.Display());
// }

// foreach(CharacterDTO characterDTO in characters.Where(c => c.YearCreated == 1995).Select(c => new CharacterDTO{ Id = c.Id, Name = c.Name, Series = c.Series }).OrderBy(c => c.Name))
// {
//   Console.WriteLine(characterDTO.Display());
// }

// how many characters in total (all series)?
int CharacterCount = characters.Count();
Console.WriteLine($"There are {CharacterCount} characters in all series");

// how many characters appear in the Mario series?
int MarioCount = characters.Where(c => c.Series.Contains("Mario")).Count();
Console.WriteLine($"There are {MarioCount} characters in the Mario series");

// how many characters appear in the Donkey Kong series?
int DkCount = characters.Where(c => c.Series.Contains("Donkey Kong")).Count();
Console.WriteLine($"There are {DkCount} characters in the Donkey Kong series");

// how many characters appear in the Mario & Donkey Kong series?
int DkMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && c.Series.Contains("Mario")).Count();
Console.WriteLine($"There are {DkMarioCount} characters that appear in Mario and Donkey Kong series");

// which characters (name only) appear in Mario and Donkey Kong?
// foreach(var obj in characters.Where(c => c.Alias.Count() == characters.Max(c => c.Alias.Count())).Select(c => new {c.Name, c.Alias})){
//   Console.WriteLine($"{obj.Name} has {obj.Alias.Count()} alias(s):\n\t{String.Join(", ", obj.Alias)}");
// }

// how many letters make up the longest character name(s)
//int LengthOfName = characters.Max(c => c.Name!.Length);
//Console.WriteLine($"There are {characters.Max(c => c.Name!.Length)} letters in the longest character's name");

// how many characters appear in Donkey Kong and not in Mario?
int DkNotMarioCount = characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Series.Contains("Mario")).Count();
Console.WriteLine($"There are {DkNotMarioCount} characters that appear in Donkey Kong and Not in Mario series");

// which characters have the longest name?
// foreach(string? name in characters.Where(c => c.Name!.Length == LengthOfName).Select(c => c.Name))
// {
//   Console.WriteLine($"\t{name}");
// }

// all characters grouped by year created
var CharactersByYearCreated = characters.GroupBy(c => c.YearCreated);
foreach (var characterByYearCreated in CharactersByYearCreated)
{
    Console.WriteLine(characterByYearCreated.Key);
    foreach (var character in characterByYearCreated)
    {
        Console.WriteLine($"\t{character.Name}");
    }
}


//[1.19a] How many character(s) were created in 1981 (all series)?
Console.WriteLine($"How many characters were created in the year 1981?: {characters.Count(c => c.YearCreated == 1981)}");

//[1.19b] List the character(s) created in that 1981 (all series) - return character name and series only.
foreach (var character in characters.Where(c => c.YearCreated == 1981).Select(c => new CharacterDTO { Id = c.Id, Name = c.Name, Series = c.Series }))
{
    Console.WriteLine($"{character.Name} - {string.Join(", ", character.Series)}");
    // We can call string.Join to convert the list into a readable string. Otherwise it prints an object rather than a string.
}
;

//[1.19c] How many character(s) were created in 1981 (Mario series)?
Console.WriteLine($"There are {characters.Where(c => c.Series.Contains("Mario") && c.YearCreated == 1981).Count()} characters created in 1981 in the Mario series.");

//[1.19d] List the character(s) created in that 1981 (Mario series) - return character name only.
// 1.) Filtering: (Where)
// 2.) Projection: (Select)
// 3.) Ordering: (None)
// 4.) Element: (None)
// 5.) Aggregation: (None)
// 6.) Quantifiers: (None)
Console.WriteLine($"These are all characters from the Mario series, created in the year of 1981: ");
foreach (var character in characters.Where(c => c.Series.Contains("Mario") && c.YearCreated == 1981).Select(c => new CharacterDTO { Id = c.Id, Name = c.Name, Series = c.Series }))
    Console.WriteLine($"{character.Name}");

//[1.19e] How many character(s) were created in 1981 (Donkey Kong series)?
Console.WriteLine($"\nHow many characters created from the Donkey Kong series in the year 1981?: {characters.Where(c => c.Series.Contains("Donkey Kong") && c.YearCreated == 1981).Count()}");

//[1.19f] List the character(s) created in 1981 (Donkey Kong series) - return character name only.
Console.WriteLine("These are the characters from the Donkey Kong series that were created in the year 1981: ");
foreach (var (character, index) in characters.Where(c => c.Series.Contains("Donkey Kong") && c.YearCreated == 1981).Select(c => new CharacterDTO { Id = c.Id, Name = c.Name, Series = c.Series }).Select((c, i) => (c, i + 1)))
{
    Console.WriteLine($"{index}.) {character.Name}");
}
;

//[1.20a] How many character(s) made their first appearance in Donkey Kong 64?
Console.WriteLine($"All characters who's first appearance where in Donkey Kong 64: {characters.Where(c => c.FirstAppearance.Contains("Donkey Kong 64")).Count()}");

//[1.20b] List the character(s) that made their first appearance in Donkey Kong 64 - return character name only.
Console.WriteLine("All characters who's first appearance is from Donkey Kong 64: ");
foreach (var character in characters.Where(c => c.FirstAppearance.Contains("Donkey Kong 64")).Select(c => new CharacterDTO { Id = c.Id, Name = c.Name, Series = c.Series }))
{
    Console.WriteLine($"{character.Name}");
}
;

//[1.21a] Are there any character(s) with no alias (all series)?
Console.WriteLine($"Are there any characters with no alias in all series?: {characters.Any(c => c.Alias.Count == 0)}");

//[1.21b] How many character(s) with no alias (all series)?
Console.WriteLine($"How many?: {characters.Where(c => c.Alias.Count == 0).Count()}");

//[1.21c] List the character(s) with no alias (all series) - return character name, alias and series only.
foreach(var character in characters.Where(c => c.Alias.Count == 0).Select(c => new CharacterDTO{ Id = c.Id, Name = c.Name, Series = c.Series, Alias = c.Alias})) 
{
    Console.WriteLine($"Name: {character.Name} \n Alias: {string.Join(", ", character.Alias)} \n Series: {string.Join(", ", character.Series)}");
};

//[1.21d] Are there any character(s) with no alias (Mario series)?
Console.WriteLine($"Are there any characters with no alias in the Mario Series?: {characters.Where(c => c.Series.Contains("Mario")).Any(c => c.Alias.Count == 0)}");

//[1.21e] How many character(s) with no alias (Mario series)?
Console.WriteLine($"How many?: {characters.Where(c => c.Series.Contains("Mario") && c.Alias.Count == 0).Count()}");

//[1.21f] List the character(s) with no alias (Mario series) - return character name and alias only.
foreach(var character in characters.Where(c => c.Series.Contains("Mario") && c.Alias.Count == 0).Select(c => new CharacterDTO{Name = c.Name, Alias = c.Alias})) {
    Console.WriteLine(character.Name + string.Join(", ", character.Alias));
};

//[1.21g] Are there any character(s) with no alias (Donkey Kong series)?
Console.WriteLine($"Are there any characters with no alias in the Donkey Kong Series?: {characters.Where(c => c.Series.Contains("Donkey Kong")).Any(c => c.Alias.Count == 0)}");

//[1.21h] How many character(s) with no alias (Donkey Kong series)?
Console.WriteLine($"How many?: {characters.Where(c => c.Series.Contains("Donkey Kong") && c.Alias.Count == 0).Count()}");

//[1.21i] List the character(s) with no alias (Donkey Kong series) - return character name and alias only.
foreach(var character in characters.Where(c => c.Series.Contains("Donkey Kong") && c.Alias.Count == 0).Select(c => new CharacterDTO{Name = c.Name, Alias = c.Alias})) {
    Console.WriteLine(character.Name + string.Join(", ", character.Alias));
};

//[1.22a] Do any character(s) have an alias of Snowmad King (return type must be boolean)?
Console.WriteLine($"Alias's that contain Snowmad King: {characters.Any(c => c.Alias.Contains("Snowmad King"))}");

//[1.22b] List the character(s) that have an alias of Snowmad King - return character name and alias only.
foreach(var character in characters.Where(c => c.Alias.Contains("Snowmad King")).Select(c => new CharacterDTO{ Name = c.Name, Alias = c.Alias })){
    Console.WriteLine($"{character.Name} | {string.Join(", ", character.Alias)}");
};

//[1.23a] Do any character(s) that have an alias of Winter Kong (return type must be boolean)?
Console.WriteLine($"Alias's that contain Winter Kong: {characters.Any(c => c.Alias.Contains("Winter Kong"))}");

//[1.23b] List the character(s) that have an alias of Winter Kong - return character name and alias only.
foreach(var character in characters.Where(c => c.Alias.Contains("Winter Kong")).Select(c => new CharacterDTO{ Name = c.Name, Alias = c.Alias })){
    Console.WriteLine($"{character.Name} | {string.Join(", ", character.Alias)}");
};

//[1.24a] How many character(s) have a species of Kremling?
Console.WriteLine(characters.Count(c => c.Species.Contains("Kremling")));

//[1.24b] List the character(s) that have a species of Kremling - return character name only.
foreach(var character in characters.Where(c => c.Species.Contains("Kremling")).Select(c => new CharacterDTO{ Name = c.Name }))
{
    Console.WriteLine(character.Name);
}
;
//[1.25a] How many character(s) in the Mario series are Human species?
Console.WriteLine(characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Human")).Count());

//[1.25b] List the character(s) in the Mario series that are Human species - return character name only.
foreach( var character in characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Human")).Select(c => new CharacterDTO{ Name = c.Name }) ) {
    Console.WriteLine(character.Name);
};

//[1.25c] How many character(s) in the Mario series are Koopa species?
Console.WriteLine(characters.Where(c => c.Series.Contains("Mario")).Count(c => c.Species.Contains("Koopa")));

//[1.25d] List the character(s) in the Mario series that are Koopa species - return character name only.
foreach(var character in characters.Where(c => c.Series.Contains("Mario") && c.Species.Contains("Koopa")).Select(c => new CharacterDTO{ Name = c.Name})) {
    Console.WriteLine(character.Name);
};

//[1.25e] How many character(s) in the Mario series are something other than Human or Koopa species?
Console.WriteLine($"Characters in Mario series that are NOT Human or Koopa: {characters.Where(c => c.Series.Contains("Mario") && !c.Species.Contains("Human") && !c.Species.Contains("Koopa")).Count()}");

//[1.25f] List the character(s) in the Mario series that are something other than Human or Koopa species - return character name and species only.
foreach( var character in characters.Where(c => c.Series.Contains("Mario") && !c.Species.Contains("Human") && !c.Species.Contains("Koopa")).Select(c => new CharacterDTO{Name = c.Name, Species = c.Species})) {
    Console.WriteLine($"Name: {character.Name}\nSpecies: {character.Species}");
}

//[1.26] List the character(s) in the Donkey Kong series that are something other than Human or Kong species - return character name and species only?
foreach( var character in characters.Where(c => c.Series.Contains("Donkey Kong") && !c.Species.Contains("Human") && !c.Species.Contains("Kong")).Select(c => new CharacterDTO{Name = c.Name, Species = c.Species})) {
    Console.WriteLine($"Name: {character.Name}\nSpecies: {character.Species}");
}
