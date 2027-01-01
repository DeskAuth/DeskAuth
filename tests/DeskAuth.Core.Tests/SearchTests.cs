// DeskAuth, based on WinAuth.
// Copyright (C) 2010-2017 Colin Mackie (WinAuth).
// Copyright (C) 2026 Nick Morphis and contributors (DeskAuth, modified from WinAuth).
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using DeskAuth.Core;

namespace DeskAuth.Core.Tests;

public class SearchTests
{
    [Theory]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("git", true)]
    [InlineData("HUB", true)]
    [InlineData(" work  github ", true)]
    [InlineData("jose", true)]
    [InlineData("github home", false)]
    [InlineData("gitlab", false)]
    public void MatchesName(string search, bool expected)
    {
        var entry = AuthenticatorEntry.CreateTotp("GitHub (work) José", new byte[20]);

        Assert.Equal(expected, entry.MatchesSearch(search));
    }
}
