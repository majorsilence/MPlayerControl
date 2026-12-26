
using System;
using Majorsilence.Forms;
using Majorsilence.Media.Videos;


namespace Majorsilence.Media.TestApp
{
    static class Test2
    {
        [STAThread]
        static void Main()
        {

            var player = Majorsilence.Media.Videos.PlayerFactory.Get(-1, Majorsilence.Media.Videos.PlayerDiscovery.FindLibMpv());


            Majorsilence.Forms.Form frm = new Majorsilence.Forms.Form();
            frm.Height = 600;
            frm.Width = 800;

            var playerControl = new Majorsilence.Media.PlayerControls.WinFormMPlayerControl(player);
            player.SetHandle(playerControl.Handle);
            playerControl.Dock = DockStyle.Fill;

            //playerControl.MPlayerPath = @"C:\path\to\mplayer.exe";
            playerControl.VideoPath = @"/home/peter/Downloads/Die Hard 2 (1990) [1080p] {5.1}/Die.Hard.2.BluRay.1080p.x264.5.1.Judas.mp4";

            frm.Controls.Add(playerControl);

            Application.Run(frm);
        }
    }


}