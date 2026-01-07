using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
	/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001D1 RID: 465
	public class CodecsTiffImageInfo
	{
		// Token: 0x060003DD RID: 989 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTiffImageInfo()
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x000034D0 File Offset: 0x000028D0
		internal unsafe CodecsTiffImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Determines if the image has no palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is saved without a palette, false if the image is saved with a palette.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060003DF RID: 991 RVA: 0x000034EC File Offset: 0x000028EC
		public unsafe bool HasNoPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 128) == 128) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image has a valid image file directory (IFD). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image has a valid IFD, false otherwise.</value>
		/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
		/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>v
		///       <noremarks /><example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00003518 File Offset: 0x00002918
		public unsafe bool IsImageFileDirectoryOffsetValid
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 32768) == 32768) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets the image file directory offset. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The image file directory offset.</value>
		/// <remarks>
		///       Use this to speed up the handling of TIFF files with many pages.
		///       </remarks>
		/// <seealso cref="T:L.Topics.LoadingAndSavingLargeTIFFFiles">Loading and Saving Large Tiff Files</seealso>
		/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00003544 File Offset: 0x00002944
		public unsafe long ImageFileDirectoryOffset
		{
			get
			{
				return *(long*)(this._fileInfo + 2168L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x0400061B RID: 1563
		private unsafe _FILEINFO* _fileInfo;
	}
}
