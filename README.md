# Decryption

A C# console app that breaks a **Caesar cipher** using frequency analysis. It was written for lab 3.2 in .NET, done alone.

## How it works

A Caesar cipher shifts every letter of a text by the same number of places in the alphabet. In English, some letters appear much more often than others, so the shift can be found without knowing the key.

1. **Reference text:** the program reads `TheRaven.txt` (English text) and counts how many times each letter (`A-Z`, `a-z`) appears. It keeps the most frequent letter.
2. **Encrypted text:** it does the same count on `Encrypted.txt`.
3. **Shift factor:** it subtracts the ASCII code of the reference's most frequent letter from the encrypted text's most frequent letter.
4. **Decryption:** it reads `Encrypted.txt` letter by letter, moves each letter by the shift factor with wrap-around in the alphabet (upper and lower case kept apart), copies everything else (spaces, punctuation, digits) unchanged, and writes the result to `Decrypted.txt`.
5. **Display:** it asks `Display the file? (y/n)` and prints the decrypted text if you answer `y`.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Three text files (not included in this repository):
  - `TheRaven.txt`: a reference English text
  - `Encrypted.txt`: the text to decrypt
  - `Decrypted.txt`: created by the program

## Setup and run

The file paths are written directly in `Program.cs` (`C:\Users\andre\OneDrive\lab3.2-cypherAndre\...`). Change the three paths at the top of `Main` to match where your files are, then:

```
dotnet run
```

## Project files

| File | Purpose |
| --- | --- |
| `Program.cs` | The whole program: letter counting, shift factor, decryption |
| `Decryption.csproj` | .NET 8 console project |
| `ConsoleApp2.sln` | Visual Studio solution |

## Limitations

- It only handles Latin letters `A-Z` and `a-z`.
- The method assumes the most frequent letter of the encrypted text matches the most frequent letter of the reference text. It can fail on short or unusual texts.
- Upper and lower case letters are counted separately.
- The file paths are hard-coded.
