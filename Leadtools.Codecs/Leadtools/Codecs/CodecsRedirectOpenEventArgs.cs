using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Information for the <see cref="E:Leadtools.Codecs.RasterCodecs.RedirectOpen">RasterCodecs.RedirectOpen</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
	// Token: 0x020001F4 RID: 500
	public class CodecsRedirectOpenEventArgs : EventArgs
	{
		/// <summary>Initializaes a new instance of the <see cref="T:Leadtools.Codecs.CodecsRedirectOpenEventArgs" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x06000468 RID: 1128 RVA: 0x000047F4 File Offset: 0x00003BF4
		public CodecsRedirectOpenEventArgs()
		{
			this._fileName = null;
			this._mode = FileMode.Open;
			this._access = FileAccess.Read;
			this._share = FileShare.None;
			this._success = true;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0000482C File Offset: 0x00003C2C
		internal void Init(string fileName, FileMode mode, FileAccess access, FileShare share)
		{
			this._fileName = fileName;
			this._mode = mode;
			this._access = access;
			this._share = share;
		}

		/// <summary>Gets the name of the file to be opened. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> containing the name of the file to be opened.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x00004688 File Offset: 0x00003A88
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		/// <summary>Gets the requested mode that determines how to open or create the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The requested open mode that determines how to open or create the file.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0000469C File Offset: 0x00003A9C
		public FileMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		/// <summary>Gets the requested mode that determines how the file can be accessed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The requested mode that determines how the file can be accessed.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000046B0 File Offset: 0x00003AB0
		public FileAccess Access
		{
			get
			{
				return this._access;
			}
		}

		/// <summary>Gets the requested mode that determines how the file will be shared by processes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The requested mode that determines how the file will be shared by processes.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x000046C4 File Offset: 0x00003AC4
		public FileShare Share
		{
			get
			{
				return this._share;
			}
		}

		/// <summary>Gets or sets a value indicating that the open operation was successful. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to indicate that the open operation was successful, otherwise; false.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartRedirecting">RasterCodecs.StartRedirecting</see></example>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000046D8 File Offset: 0x00003AD8
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000046EC File Offset: 0x00003AEC
		public bool Success
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._success;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._success = value;
			}
		}

		// Token: 0x0400068A RID: 1674
		private string _fileName;

		// Token: 0x0400068B RID: 1675
		private FileMode _mode;

		// Token: 0x0400068C RID: 1676
		private FileAccess _access;

		// Token: 0x0400068D RID: 1677
		private FileShare _share;

		// Token: 0x0400068E RID: 1678
		private bool _success;
	}
}
