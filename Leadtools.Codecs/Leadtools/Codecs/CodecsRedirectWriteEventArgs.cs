using System;

namespace Leadtools.Codecs
{
	/// <summary>Information for the <see cref="E:Leadtools.Codecs.RasterCodecs.RedirectWrite">RasterCodecs.RedirectWrite</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
	// Token: 0x020001F6 RID: 502
	public class CodecsRedirectWriteEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsRedirectWriteEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x06000476 RID: 1142 RVA: 0x000048A8 File Offset: 0x00003CA8
		public CodecsRedirectWriteEventArgs()
		{
			this._buffer = IntPtr.Zero;
			this._count = 0;
			this._written = 0;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000048D4 File Offset: 0x00003CD4
		internal void Init(IntPtr buffer, int count)
		{
			this._buffer = buffer;
			this._count = count;
			this._written = 0;
		}

		/// <summary>Gets a pointer to the unmanaged memory buffer from which this write operation should copy the data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A pointer to the unmanaged memory buffer from which this write operation should copy the data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00004754 File Offset: 0x00003B54
		public IntPtr Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets the number of bytes that this write operation request. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The number of bytes that this write operation request and should copied from <see cref="P:Leadtools.Codecs.CodecsRedirectWriteEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000476C File Offset: 0x00003B6C
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		/// <summary>Gets or sets the actual number of bytes that this write operation has copied to <see cref="P:Leadtools.Codecs.CodecsRedirectWriteEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The actual number of bytes that this read write operation has copied to <see cref="P:Leadtools.Codecs.CodecsRedirectWriteEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00004780 File Offset: 0x00003B80
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00004794 File Offset: 0x00003B94
		public int Written
		{
			get
			{
				return this._written;
			}
			set
			{
				this._written = value;
			}
		}

		// Token: 0x04000692 RID: 1682
		private IntPtr _buffer;

		// Token: 0x04000693 RID: 1683
		private int _count;

		// Token: 0x04000694 RID: 1684
		private int _written;
	}
}
