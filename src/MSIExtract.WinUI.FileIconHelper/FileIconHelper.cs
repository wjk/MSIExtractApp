// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Gdi;
using Windows.Win32.UI.Shell;

namespace MSIExtract;

/// <summary>
/// Contains helper methods to get the icon for a given file, as displayed in File Explorer.
/// </summary>
public sealed class FileIconHelper
{
    /// <summary>
    /// Gets the icon for a given file <paramref name="path"/>, as displayed in File Explorer.
    /// </summary>
    /// <param name="path">
    /// The path to a file.
    /// </param>
    /// <param name="size">
    /// The size of the icon to return, in physical pixels. The resulting <see cref="BitmapSource"/>
    /// will be square, with the length of each side equal to this value.
    /// </param>
    /// <returns>
    /// A <see cref="BitmapSource"/>.
    /// </returns>
    public static unsafe BitmapSource? GetIconForFile(string path, int size)
    {
        HRESULT hr = NativeMethods.SHCreateItemFromParsingName(path, null, out IShellItem2 item);
        hr.ThrowOnFailure();

        IShellItemImageFactory imageFactory = (IShellItemImageFactory)item;
        imageFactory.GetImage(new SIZE(size, size), SIIGBF.SIIGBF_RESIZETOFIT | SIIGBF.SIIGBF_ICONONLY, out DeleteObjectHBITMAPSafeHandle? bitmapHandle);

        if (bitmapHandle != null)
        {
            HDC hDC = NativeMethods.CreateCompatibleDC();
            NativeMethods.SelectObject(hDC, bitmapHandle);

            BITMAP header;

            using (DeleteObjectHBITMAPSafeHandle.LeaseScope lease = bitmapHandle.Lease())
            {
                NativeMethods.GetObject(lease.Value, Marshal.SizeOf<BITMAP>(), &header);
            }

            int bufferSize = header.bmWidth * header.bmHeight * (header.bmBitsPixel / 8);
            byte[] buffer = new byte[bufferSize];

            fixed (byte* bufferPtr = buffer)
            {
                BITMAPINFO info; // Unused, but it must be present or we'll crash.
                NativeMethods.GetDIBits(hDC, bitmapHandle, 0, Convert.ToUInt32(header.bmHeight), bufferPtr, &info, DIB_USAGE.DIB_RGB_COLORS);
            }

            WriteableBitmap bitmap = new WriteableBitmap(size, size);
            bitmap.PixelBuffer.AsStream().Write(buffer);
            NativeMethods.DeleteDC(hDC);

            return bitmap;
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Gets the icon for a given file <paramref name="path"/>, as displayed in File Explorer.
    /// </summary>
    /// <param name="path">
    /// The path to a file.
    /// </param>
    /// <param name="logicalSize">
    /// The size of the icon to return, in logical pixels.
    /// </param>
    /// <param name="targetRoot">
    /// A <see cref="XamlRoot"/> representing the surface on which the icon is to be displayed.
    /// Used to DPI-scale the <paramref name="logicalSize"/>.
    /// </param>
    /// <returns>
    /// A <see cref="BitmapSource"/>.
    /// </returns>
    public static BitmapSource? GetIconForFile(string path, int logicalSize, XamlRoot targetRoot)
    {
        int physicalSize = (int)Math.Round(logicalSize * targetRoot.ContentIslandEnvironment.DisplayScale);
        physicalSize = Math.Min(physicalSize, 256);

        return GetIconForFile(path, physicalSize);
    }
}
