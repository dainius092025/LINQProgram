# Digimon LINQ Program

This project shows how to read data from a CSV file, store it in objects, and perform LINQ queries on the data. The program shows how to perform operations like filtering, sorting, and grouping using LINQ.

## Project Structure

### 1. `Digimon` Class

- A blueprint for creating Digimon objects.
- Properties include:
  - `Number`, `Name`, `Stage`, `Type`, `Attribute`
  - `Memory`, `EquipSlots`, `HP`, `SP`, `Atk`, `Def`, `Int`, `Spd`

### 2. `Reader` Class

- Responsible for reading the CSV file (`digimonlist.csv`) and creating a list of Digimon objects.
- Steps:
  1. Creates an empty list `allDigimons` to hold Digimon objects.
  2. Reads all lines from `digimonlist.csv` into an array.
  3. Loops through each line (skipping the header).
  4. Splits each line by commas.
  5. Creates a new `Digimon` object using the data.
  6. Adds the Digimon object to the list.
  7. Returns the list of all Digimons.

### 3. `Program` Class

- Main entry point of the program.
- Steps:
  1. Creates an instance of `Reader` to read the CSV file.
  2. Calls `ReadList()` to get all Digimons.
  3. Demonstrates LINQ queries:
     - Selecting all names: `digimons.Select(d => d.Name)`
     - Filtering and sorting Digimons by HP
     - Creating a temporary object with only `Name`, `Atk`, and `Attribute`
     - Sorting the Digimons by `Attribute`
     - Grouping Digimons by `Attribute` and printing the count of groups
- Uses `Console.WriteLine()` to output results.
