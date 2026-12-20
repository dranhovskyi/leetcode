#!/usr/bin/env python3
"""Scaffold a new LeetCode problem (C# project with NUnit tests + Python file) and add it to LeetCode.sln.

Usage:
    python3 new_problem.py 9 "Palindrome Number"
"""
import os
import re
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent

# Test packages added to every C# project (keep in sync with existing Problems/*/*.csproj).
TEST_SDK_VERSION = "18.13.0"
NUNIT_VERSION = "5.0.0"
NUNIT_ADAPTER_VERSION = "6.4.0"


def main() -> None:
    if len(sys.argv) != 3:
        sys.exit(__doc__)

    number, title = int(sys.argv[1]), sys.argv[2]
    words = re.findall(r"[A-Za-z0-9]+", title)
    pascal = "".join(w[0].upper() + w[1:] for w in words)
    snake = "_".join(w.lower() for w in words)
    slug = "-".join(w.lower() for w in words)
    name = f"{number:04d}.{pascal}"
    folder = ROOT / "Problems" / name

    if folder.exists():
        sys.exit(f"{folder} already exists")
    folder.mkdir(parents=True)

    files = {
        f"{name}.csproj": f"""<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <RootNamespace>LeetCode.{pascal}</RootNamespace>
    <!-- Keep our own Program.cs as the entry point; don't let Test.Sdk generate one. -->
    <GenerateProgramFile>false</GenerateProgramFile>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="{TEST_SDK_VERSION}" />
    <PackageReference Include="NUnit" Version="{NUNIT_VERSION}" />
    <PackageReference Include="NUnit3TestAdapter" Version="{NUNIT_ADAPTER_VERSION}" />
  </ItemGroup>

</Project>
""",
        "SolutionUnitTests.cs": f"""using NUnit.Framework;

namespace LeetCode.{pascal};

[TestFixture]
public class SolutionUnitTests
{{
    // [TestCase(input, expected)]
    [Test]
    public void Test1()
    {{
        var solution = new Solution();

        // var result = solution.Method(input);
        // Assert.That(result, Is.EqualTo(expected));
        Assert.Inconclusive("Add test cases from the problem examples.");
    }}
}}
""",
        "Solution.cs": f"""namespace LeetCode.{pascal};

// https://leetcode.com/problems/{slug}/
public class Solution
{{
}}
""",
        "Program.cs": f"""using LeetCode.{pascal};

var solution = new Solution();

// Console.WriteLine(solution.Method(input));
""",
        f"{snake}.py": f"""# https://leetcode.com/problems/{slug}/
from typing import List, Optional


class Solution:
    pass


if __name__ == "__main__":
    solution = Solution()
    # print(solution.method(input))
""",
    }
    for file_name, content in files.items():
        (folder / file_name).write_text(content)

    dotnet = shutil.which("dotnet") or os.path.expanduser("~/.dotnet/dotnet")
    subprocess.run([dotnet, "sln", str(ROOT / "LeetCode.sln"), "add", str(folder / f"{name}.csproj")], check=True)
    print(f"Created {folder.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
