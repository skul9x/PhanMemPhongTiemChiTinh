using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to GIF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001CE RID: 462
	public class CodecsGifImageInfo
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsGifImageInfo()
		{
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00003298 File Offset: 0x00002698
		internal unsafe CodecsGifImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Determines whether or not the image has animation looping. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image has animation looping, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000032B4 File Offset: 0x000026B4
		public unsafe bool HasAnimationLoop
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 32) == 32) ? 1 : 0) != 0;
			}
		}

		/// <summary>Determines whether or not the image has animation looping enabled. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>non-zero if the image has animation looping enabled, zero otherwise.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060003CD RID: 973 RVA: 0x000032DC File Offset: 0x000026DC
		public unsafe int AnimationLoop
		{
			get
			{
				return *(int*)(this._fileInfo + 1128L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the animation width. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation width, in pixels.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000032FC File Offset: 0x000026FC
		public unsafe int AnimationWidth
		{
			get
			{
				return *(int*)(this._fileInfo + 1132L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the animation height. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation height, in pixels.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060003CF RID: 975 RVA: 0x0000331C File Offset: 0x0000271C
		public unsafe int AnimationHeight
		{
			get
			{
				return *(int*)(this._fileInfo + 1136L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Determines whether or not the image has animation background. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image has animation background, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000333C File Offset: 0x0000273C
		public unsafe bool HasAnimationBackground
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 8) == 8) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets the animation background. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation background.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00003360 File Offset: 0x00002760
		public unsafe RasterColor AnimationBackground
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(int*)(this._fileInfo + 1140L / (long)sizeof(_FILEINFO))));
			}
		}

		/// <summary>Determines whether or not the image has animation palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image has animation palette, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00003384 File Offset: 0x00002784
		public unsafe bool HasAnimationPalette
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 16) == 16) ? 1 : 0) != 0;
			}
		}

		/// <summary>Gets the animation palette. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The animation palette.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x060003D3 RID: 979 RVA: 0x000033AC File Offset: 0x000027AC
		public unsafe RasterColor[] GetAnimationPalette()
		{
			IntPtr src = new IntPtr((void*)(this._fileInfo + 1144L / (long)sizeof(_FILEINFO)));
			return RasterColor.Convert(src, 256);
		}

		/// <summary>Determines whether or not the image is interlaced. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is interlaced, false otherwise.</value>
		/// <seealso cref="T:L.Topics.ImplementingJbigFeatures">Implementing GIF Features</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x000033D8 File Offset: 0x000027D8
		public unsafe bool IsInterlaced
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 1) == 1) ? 1 : 0) != 0;
			}
		}

		// Token: 0x04000618 RID: 1560
		private unsafe _FILEINFO* _fileInfo;
	}
}
