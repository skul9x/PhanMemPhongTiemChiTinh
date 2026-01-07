using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to JPEG and LEAD CMP images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001D0 RID: 464
	public class CodecsJpegImageInfo
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsJpegImageInfo()
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00003440 File Offset: 0x00002840
		internal unsafe CodecsJpegImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Determines whether or not the image is progressive. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is progressive, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ControllingProgressiveLoadsAndSaves">Controlling Progressive Loads and Saves</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000345C File Offset: 0x0000285C
		public unsafe bool IsProgressive
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 2) == 2) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image uses lossless JPEG compression. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image uses lossles JPEG compression, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00003480 File Offset: 0x00002880
		public unsafe bool IsLossless
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 1024) == 1024) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image file has a stamp stored. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if a stamp image is stored in the image file, false otherwise.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060003DC RID: 988 RVA: 0x000034AC File Offset: 0x000028AC
		public unsafe bool HasStamp
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 4) == 4) ? 1 : 0) != 0;
			}
		}

		// Token: 0x0400061A RID: 1562
		private unsafe _FILEINFO* _fileInfo;
	}
}
