using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Base class for the <see cref="T:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs" /> and <see cref="T:Leadtools.Codecs.CodecsLoadAsyncCompletedEventArgs" /> classes. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.Codecs.RasterCodecs" /> class supports asynchronous operations for getting information and loading of images through the
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> and <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see>
	///       methods. These methods will not block the calling thread and perform their work in the background. When the operation is completed, the
	///       <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> or
	///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see> events will fire with the operation status and result.</para>
	///   <para>Both of these events use data arguments object of classes derived from <see cref="T:Leadtools.Codecs.CodecsAsyncCompletedEventArgs" />. For more information,
	///       refer to <see cref="T:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs" /> and <see cref="T:Leadtools.Codecs.CodecsLoadAsyncCompletedEventArgs" />.</para>
	///   <para>The <see cref="T:Leadtools.Codecs.CodecsAsyncCompletedEventArgs" /> class derives from .NET <see cref="T:System.ComponentModel.AsyncCompletedEventArgs">System.ComponentModel.AsyncCompletedEventArgs</see>
	///       and use this class properties to provide information on the status of the asynchronous operation.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> and
	///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see></example>
	// Token: 0x020001D7 RID: 471
	public abstract class CodecsAsyncCompletedEventArgs : AsyncCompletedEventArgs
	{
		/// <summary>Creates new instance of the <see cref="T:Leadtools.Codecs.CodecsAsyncCompletedEventArgs" /> with the specified parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="uri">The <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> this asynchronous operation is using.</param>
		/// <param name="stream">The <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> this asynchronous operation is using.</param>
		/// <param name="fileName">The file name this asynchronous operation is using.</param>
		/// <param name="error">Any error that occurred during the asynchronous operation.</param>
		/// <param name="cancelled">A value indicating whether the asynchronous operation was canceled.</param>
		/// <param name="userState">The optional user-supplied state object passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>
		///       or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> method that initialized the construction of this object.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> and
		///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see></example>
		// Token: 0x06000429 RID: 1065 RVA: 0x00003D28 File Offset: 0x00003128
		protected CodecsAsyncCompletedEventArgs(Uri uri, Stream stream, string fileName, Exception error, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState) : base(error, cancelled, userState)
		{
			this._uri = uri;
			this._stream = stream;
			this._fileName = fileName;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00003D10 File Offset: 0x00003110
		private CodecsAsyncCompletedEventArgs() : base(null, false, null)
		{
		}

		/// <summary>Gets the URI this asynchronous operation is using. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> this asynchronous operation is using.</value>
		/// <remarks>
		///   <para>Only one of the following can be a valid value (not a null reference) at any time: <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" />, <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> or <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" />.
		///       The property that contains a valid reference depends on what version of <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>
		///       or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> method has been called.</para>
		///   <para>For example, if
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.Uri,System.Object)">RasterCodecs.LoadAsync(Uri uri, object userState)</see> is being called, the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> will contain the same URI passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will both be null. If 
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,System.Object)">RasterCodecs.LoadAsync(String fileName, object userState)</see> is being called,
		///       the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will contain the same file name string value passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> will both be null and so on.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> and
		///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see></example>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00003C98 File Offset: 0x00003098
		public Uri Uri
		{
			get
			{
				return this._uri;
			}
		}

		/// <summary>Gets the stream this asynchronous operation is using. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> this asynchronous operation is using.</value>
		/// <remarks>
		///   <para>Only one of the following can be a valid value (not a null reference) at any time: <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" />, <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> or <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" />.
		///       The property that contains a valid reference depends on what version of <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>
		///       or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> method has been called.</para>
		///   <para>For example, if
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.Uri,System.Object)">RasterCodecs.LoadAsync(Uri uri, object userState)</see> is being called, the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> will contain the same URI passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will both be null. If
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,System.Object)">RasterCodecs.LoadAsync(String fileName, object userState)</see> is being called,
		///       the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will contain the same file name string value passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> will both be null and so on.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> and
		///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see></example>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00003CAC File Offset: 0x000030AC
		public Stream Stream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>Gets the file name this asynchronous operation is using. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The file name this asynchronous operation is using.</value>
		/// <remarks>
		///   <para>Only one of the following can be a valid value (not a null reference) at any time: <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" />, <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> or <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" />.
		///       The property that contains a valid reference depends on what version of <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>
		///       or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> method has been called.</para>
		///   <para>For example, if
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.Uri,System.Object)">RasterCodecs.LoadAsync(Uri uri, object userState)</see> is being called, the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> will contain the same URI passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will both be null. If 
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,System.Object)">RasterCodecs.LoadAsync(String fileName, object userState)</see> is being called,
		///       the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will contain the same file name string value passed to the method
		///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> will both be null and so on.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> and
		///       <see cref="E:Leadtools.Codecs.RasterCodecs.LoadAsyncCompleted">RasterCodecs.LoadAsyncCompleted</see></example>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00003CC0 File Offset: 0x000030C0
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		// Token: 0x0400062B RID: 1579
		private Uri _uri;

		// Token: 0x0400062C RID: 1580
		private Stream _stream;

		// Token: 0x0400062D RID: 1581
		private string _fileName;
	}
}
