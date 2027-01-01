// Majorsilence.Media.PlayerControls — GTK 4 usage example.
//
// This file is documentation, not a buildable project: it isn't compiled into the
// Majorsilence.Media.PlayerControls assembly (see the `Compile Remove` in Majorsilence.Media.PlayerControls.csproj) and isn't
// meant to be dropped into your project as-is. Copy the parts you need. See ../README.md for
// the full write-up.
//
// Packages needed:
//   dotnet add package Majorsilence.Media.PlayerControls
//   dotnet add package Majorsilence.Media.Videos
//   dotnet add package Majorsilence.Forms
//   dotnet add package Majorsilence.Forms.Gtk4
//
// GTK 4 itself must be installed too (libgtk-4-1 on Debian/Ubuntu, gtk4 on Fedora/Arch).

using System;
using Majorsilence.Media.PlayerControls;
using Majorsilence.Forms;
using Majorsilence.Forms.Gtk4;
using Majorsilence.Media.Videos;

namespace Majorsilence.Media.PlayerControls.Examples.Gtk4;

// ── Option A: Majorsilence.Forms owns the whole app, running on real GTK 4 windows ────────────
internal static class WholeAppOnGtk4
{
    [STAThread]
    private static void Main()
    {
        // This is the only line that differs from running the same MainForm on another backend.
        Gtk4Application.Use();

        Application.Run(new MainForm());
    }
}

internal sealed class MainForm : Form
{
    public MainForm()
    {
        Text = "Majorsilence.Media.PlayerControls on GTK 4";
        Width = 900;
        Height = 600;

        var player = new WinFormMPlayerControl
        {
            Dock = DockStyle.Fill,
            VideoPath = "/home/me/videos/sample.mp4",
            MPlayerPath = "/usr/lib/x86_64-linux-gnu/libmpv.so.2",
        };
        player.SetPlayer(PlayerFactory.Get(player.Handle, player.MPlayerPath));

        Controls.Add(player);
    }
}

// ── Option B: embed the control inside an existing GTK 4 (gir.core) app ───────────────────────
internal static class EmbedInExistingGtk4App
{
    // Call this once GTK is running, for example from your Gtk.Application's OnActivate handler.
    private static void AttachToExistingBox(global::Gtk.Box existingBox)
    {
        // Needed before SetPlayer, which starts a timer on the backend.
        Gtk4Application.Use();

        var player = new WinFormMPlayerControl
        {
            VideoPath = "/home/me/videos/sample.mp4",
            MPlayerPath = "/usr/lib/x86_64-linux-gnu/libmpv.so.2",
        };
        player.SetPlayer(PlayerFactory.Get(player.Handle, player.MPlayerPath));

        global::Gtk.Widget host = player.ToGtkWidget();
        host.Hexpand = true;
        host.Vexpand = true;
        existingBox.Append(host);
    }
}
