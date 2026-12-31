# Majorsilence.Media.Videos

A .NET wrapper for playing, inspecting and converting audio and video with libmpv, MPlayer, ffmpeg, ffprobe and
mencoder.

For ready-made player controls, see
[Majorsilence.Media.PlayerControls](https://www.nuget.org/packages/Majorsilence.Media.PlayerControls).

## Install

```bash
dotnet add package Majorsilence.Media.Videos
```

The package does not include the media programs. Install the ones you use, for example on Ubuntu or Debian:

```bash
sudo apt-get install mplayer mencoder ffmpeg
```

libmpv is a separate package, whose name depends on the version of your distribution (such as `libmpv2` or `libmpv1`).

## Play a file

```csharp
using Majorsilence.Media.Videos;

// windowHandle is the native handle of the window or control to draw in.
// The path picks the backend: one containing "mplayer" uses MPlayer, one containing "libmpv" uses libmpv.
// PlayerFactory.Get returns null for a path it does not recognise.
using Player player = PlayerFactory.Get(windowHandle, "/usr/lib/x86_64-linux-gnu/libmpv.so.2");

player.CurrentPosition += (sender, e) => Console.WriteLine($"{e.Value} seconds");
player.VideoExited += (sender, e) => Console.WriteLine("Finished");
player.Play("video.mp4");
```

`CurrentPosition` and `VideoExited` can be raised on a background thread, so switch to your UI thread before touching
controls.

libmpv needs the `LC_NUMERIC` environment variable set to `C` before your program starts:

```bash
LC_NUMERIC=C dotnet YourApp.dll
```

## Read a file's details

```csharp
using Majorsilence.Media.Videos;

using Discover info = new FfmpegDiscover("video.mp4", "/usr/bin/ffprobe");
info.Execute();
Console.WriteLine($"{info.Width}x{info.Height}, {info.Length} seconds");
```

`MPlayerDiscover` and `MpvDiscover` do the same using MPlayer and libmpv, and also list audio tracks and subtitles.

## Convert a file

```csharp
using Majorsilence.Media.Videos;

IVideoEncoder encoder = new Ffmpeg("/usr/bin/ffmpeg");
encoder.Convert2X264("input.mkv", "output.mp4");
```

`Mencoder` is an alternative encoder, and `SlideShow` makes a video from a list of images.

## License

LGPL-2.1-or-later. The media programs have their own licenses. Source: https://github.com/majorsilence/MPlayerControl
