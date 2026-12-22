using System;
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private PhotoCamera lens;
        private PhotoAlbum album;
        private Page photoOrigin;
        private bool showingAlbum, takingPhoto, albumHidden;

        private string PhotoDirectory
        {
            get
            {
#if REGAME_QA
                if (reviewing) return reviewPhotos;
#endif
                return Path.Combine(Application.persistentDataPath,"Photos");
            }
        }

        private float SkyTime => page == Page.Photo && lens.Light >= 0 ? DayAt(lens.Light) : worldClock+daylightOffset;

        private void BeginPhotos()
        {
            if (page is not (Page.Pause or Page.Play)) return;
            photoOrigin = page;
            lens = new PhotoCamera(hero,eyes);
            album ??= new PhotoAlbum(PhotoDirectory);
            showingAlbum = takingPhoto = albumHidden = false;
            Go(Page.Photo);
            lens.Apply(hero,eyes);
        }

        private void EndPhotos(bool toPause = false)
        {
            showingAlbum = takingPhoto = false;
            album?.Dispose();
            lens = null;
            if (level.Zone == Region.Home) sky.Daylight(worldClock+daylightOffset);
            Go(toPause ? Page.Pause : photoOrigin);
        }

        private void PhotoStep(PlayerInput input, float dt)
        {
            if (takingPhoto) return;
            if (input.Photo) { EndPhotos(); return; }
            if (showingAlbum)
            {
                if (input.Album || input.Cancel || input.Skill)
                {
                    album.Dispose();
                    showingAlbum = false;
                    alertTime = 0;
                    return;
                }
                if (input.Hide) albumHidden = !albumHidden;
                int direction = input.Nav != 0 ? input.Nav : -input.Scroll;
                if (direction != 0) Browse(direction);
                return;
            }
            if (input.Cancel) { EndPhotos(); return; }
            if (input.Album) { Browse(0); return; }
            lens.Step(input,dt,hero,level.Zone == Region.Home);
            lens.Apply(hero,eyes);
            if (input.Attack || input.Accept) TakePhoto();
        }

        private void TakePhoto()
        {
            if (takingPhoto) return;
            album ??= new PhotoAlbum(PhotoDirectory);
            takingPhoto = true;
            StartCoroutine(CaptureView(lens,page));
        }

        private void Browse(int direction)
        {
            alertTime = 0;
            try
            {
                if (!showingAlbum)
                {
                    album.Scan();
                    showingAlbum = true;
                    albumHidden = false;
                }
                else album.Select(direction);
                sounds.Sound(Cue.Turn,.62f);
            }
            catch (Exception error) when (PhotoError(error))
            {
                Notify(T("无法读取照片。请检查照片目录的权限。","Could not read photos. Check folder permissions."),Sunset);
            }
        }

        private static bool PhotoError(Exception error) => error is IOException or UnauthorizedAccessException
            or ArgumentException or InvalidOperationException or UnityException or System.Security.SecurityException;

        private IEnumerator CaptureView(PhotoCamera requested, Page origin)
        {
            // Let the camera render the new framing and any lighting change without the viewfinder.
            yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D capture = null;
            try
            {
                if (page != origin || lens != requested || !takingPhoto) yield break;
                capture = ScreenCapture.CaptureScreenshotAsTexture();
                album.Save(capture,level.Zone);
                sounds.Sound(Cue.Take);
                Notify(origin == Page.Photo ? T($"照片已保存   ·   {Hot(Bind.Album)}  查看相册",$"Photo saved   ·   {Hot(Bind.Album)}   Open album") :
                    T("已存入旅行相册","Saved to your travel album"),Sea,1.8f);
            }
            catch (Exception error) when (PhotoError(error))
            {
                Debug.LogWarning("Photo capture failed. "+error.GetType().Name);
                Notify(T("照片未保存。请检查磁盘空间与写入权限。","Photo not saved. Check storage and permissions."),Sunset,4);
            }
            finally
            {
                if (capture) Destroy(capture);
                if (lens == requested) takingPhoto = false;
            }
        }
    }
}
