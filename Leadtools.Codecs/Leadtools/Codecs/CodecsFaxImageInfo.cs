using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to FAX images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001CF RID: 463
	public class CodecsFaxImageInfo
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsFaxImageInfo()
		{
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000033FC File Offset: 0x000027FC
		internal unsafe CodecsFaxImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Determines whether or not the image is compressed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the image is compressed, false otherwise.</value>
		/// <seealso cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</seealso>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00003418 File Offset: 0x00002818
		public unsafe bool IsCompressed
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(int*)(this._fileInfo + 1124L / (long)sizeof(_FILEINFO)) & 64) == 64) ? 1 : 0) != 0;
			}
		}

		// Token: 0x04000619 RID: 1561
		private unsafe _FILEINFO* _fileInfo;
	}
}
