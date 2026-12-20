# LeetCode

LeetCode solutions in **C#** and **Python**. Each problem has its own folder with both versions side by side:

```
LeetCode.sln
Directory.Build.props        # shared settings for all C# projects (net8.0, nullable, ...)
new_problem.py               # creates a new problem folder
Problems/
  0001.TwoSum/
    0001.TwoSum.csproj       # one small console project per problem
    Solution.cs              # the LeetCode solution class
    Program.cs               # runs the examples (put breakpoints here or in Solution.cs)
    SolutionUnitTests.cs     # NUnit tests for the examples
    two_sum.py               # Python version, with its own __main__ runner
  0002.AddTwoNumbers/
  ...
```

## Run / debug

**Rider / Visual Studio:** open `LeetCode.sln`. Each problem is its own startup project, so pick it in
the run configuration list and press Run or Debug.

**VS Code:** open the repo folder, open any file in a problem folder, pick a config in Run and Debug and press F5:
- `C#: Debug current problem` builds and debugs the C# project in that folder.
- `Python: Debug current file` debugs the open `.py` file.

**Terminal:**
```bash
dotnet run --project Problems/0001.TwoSum
python3 Problems/0001.TwoSum/two_sum.py
dotnet build LeetCode.sln              # build everything
dotnet test Problems/0001.TwoSum       # run one problem's tests
dotnet test LeetCode.sln               # run all tests
```

**Tests:** every C# project references `NUnit`, `NUnit3TestAdapter` and `Microsoft.NET.Test.Sdk`, so Rider shows
run/debug buttons next to each test. `GenerateProgramFile=false` keeps `Program.cs` as the entry point, so the project
still works with `dotnet run`.

## Add a new problem

```bash
python3 new_problem.py 9 "Palindrome Number"
```
This creates `Problems/0009.PalindromeNumber/` with the `.csproj`, `Solution.cs`, `Program.cs`,
`SolutionUnitTests.cs` and `palindrome_number.py`, and adds the project to `LeetCode.sln`.
