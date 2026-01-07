using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides information specific to PSD images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001D2 RID: 466
	public class CodecsPsdImageInfo
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPsdImageInfo()
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00003564 File Offset: 0x00002964
		internal unsafe CodecsPsdImageInfo(_FILEINFO* fileInfo)
		{
			this._fileInfo = fileInfo;
		}

		/// <summary>Gets the number of layers in the PSD file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that represents the number of layers in the PSD file.</value>
		/// <remarks>
		///   <para>If this value is 0, then the PSD file does not contain any layers.</para>
		///   <para>For more information on PSD layers, refer to the FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00003580 File Offset: 0x00002980
		public unsafe int Layers
		{
			get
			{
				return *(int*)(this._fileInfo + 2176L / (long)sizeof(_FILEINFO));
			}
		}

		/// <summary>Gets the number of channels in the PSD file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>An integer value that represents the number of channels in the PSD file.</value>
		/// <remarks>
		///   <para>If this value is 0, then the PSD file does not contain any channel.</para>
		///   <para>For more information on PSD channels, refer to the FILE FORMATS SPECIFICATION from Adobe.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000035A0 File Offset: 0x000029A0
		public unsafe int Channels
		{
			get
			{
				return *(int*)(this._fileInfo + 2184L / (long)sizeof(_FILEINFO));
			}
		}

		// Token: 0x0400061C RID: 1564
		private unsafe _FILEINFO* _fileInfo;
	}
}
