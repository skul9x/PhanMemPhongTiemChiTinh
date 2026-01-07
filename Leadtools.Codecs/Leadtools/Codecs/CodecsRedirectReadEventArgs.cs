using System;

namespace Leadtools.Codecs
{
	/// <summary>Information for the <see cref="E:Leadtools.Codecs.RasterCodecs.RedirectRead">RasterCodecs.RedirectRead</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
	// Token: 0x020001F5 RID: 501
	public class CodecsRedirectReadEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsRedirectReadEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x06000470 RID: 1136 RVA: 0x00004858 File Offset: 0x00003C58
		public CodecsRedirectReadEventArgs()
		{
			this._buffer = IntPtr.Zero;
			this._count = 0;
			this._read = 0;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00004884 File Offset: 0x00003C84
		internal void Init(IntPtr buffer, int count)
		{
			this._buffer = buffer;
			this._count = count;
			this._read = 0;
		}

		/// <summary>Gets a pointer to the unmanaged memory buffer into which this read operation should copy the data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A pointer to the unmanaged memory buffer into which this read request should copy data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00004700 File Offset: 0x00003B00
		public IntPtr Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets the number of bytes that this read operation request. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The number of bytes that this read operation request and should copied to <see cref="P:Leadtools.Codecs.CodecsRedirectReadEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00004718 File Offset: 0x00003B18
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets or sets the actual number of bytes that this read operation has copied to <see cref="P:Leadtools.Codecs.CodecsRedirectReadEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The actual number of bytes that this read operation has copied to <see cref="P:Leadtools.Codecs.CodecsRedirectReadEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000472C File Offset: 0x00003B2C
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00004740 File Offset: 0x00003B40
		public int Read
		{
			get
			{
				return this._read;
			}
			set
			{
				this._read = value;
			}
		}

		// Token: 0x0400068F RID: 1679
		private IntPtr _buffer;

		// Token: 0x04000690 RID: 1680
		private int _count;

		// Token: 0x04000691 RID: 1681
		private int _read;
	}
}
