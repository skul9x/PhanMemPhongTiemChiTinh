using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Contains data for the <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.Codecs.RasterCodecs" /> class supports getting information on image files asynchronously using the
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> methods. When calling any of these methods, the caller thread
	///       will not be blocked and the method will return instantly with an instance <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> that is in a loading status
	///       (<see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> set to <strong>true</strong>). You should not use the other properties of this
	///       object while the object is in loading status.</para>
	///   <para>When the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object finishes getting the information on the file, the various properties of the
	///       <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> will be populated with the image file information and the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see>
	///       property will be set to <strong>false</strong>.</para>
	///   <para>It is recommended that you do not poll for the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> property to check when the
	///       image information has been collected, instead, subscribe to the <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>
	///       event to get notification on when the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)" /> operation is completed and if any errors occurred.</para>
	///   <para>The <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event data will also contain the same
	///       object returned from <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> so you do not have to keep the original
	///       object in your application.</para>
	///   <para>The <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event use data argument object of
	///       type <see cref="T:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs" />. This class contains the following properties:</para>
	///   <list type="table">
	///     <listheader>
	///       <term>Property</term>
	///       <description>Description</description>
	///     </listheader>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri">Uri</see>, <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream">Stream</see> and
	///            <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName">FileName</see></term>
	///       <description>
	///         <para>Contains the URI, stream or file name passed to the method that initialized this asynchronous operation.</para>
	///         <para>Only one of these properties can be a valid value (not a null reference) at any time The property that contains a valid reference depends on what
	///       version of <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> method has been called.</para>
	///         <para>For example, if
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.Uri,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync(Uri uri, bool totalPages, int pageNumberobject, object userState)</see> is being called,
	///       the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> will contain the same URI passed to the method while
	///       <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will both be null. If
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync(string fileName, bool totalPages, int pageNumberobject, object userState)</see> is being called,
	///       the <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.FileName" /> will contain the same file name string value passed to the method
	///       while <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Uri" /> and <see cref="P:Leadtools.Codecs.CodecsAsyncCompletedEventArgs.Stream" /> will both be null and so on.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs.Info">Info</see>
	///       </term>
	///       <description>
	///         <para>Contains the <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> class instance that contains the information about the image file. This instance is the same
	///       object returned from the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> method. While the asynchronous operation
	///       is running, the value of the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> will be <strong>true</strong> indicating that
	///       the object is being populated with the information and should not be used. Whe the asynchronous operation compelets, the
	///       <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event will fire and
	///       <see cref="P:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs.Info">Info</see> will contain the final and ready to use object. If an error occurs,
	///       this property will be set to null and the object is disposed internally by the toolkit.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Error">Error</see>
	///       </term>
	///       <description>
	///         <para>Contains any errors that might have occured during the asynchronous operation. You musg check this value when the
	///       <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event fires and make sure it does not
	///       contain a valid <see cref="T:System.Exception" /> object.</para>
	///       </description>
	///     </item>
	///     <item>
	///       <term>
	///         <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Cancelled">Cancelled</see>
	///       </term>
	///       <description>
	///         <para>Contains a value indicating whether an asynchronous operation has been canceled. For example, by calling <see cref="M:Leadtools.Codecs.RasterCodecs.CancelAsync">RasterCodecs.CancelAsync</see> when using <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> with a URL</para>
	///       </description>
	///     </item>
	///   </list>
	/// </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>.</example>
	// Token: 0x020001D8 RID: 472
	public class CodecsGetInformationAsyncCompletedEventArgs : CodecsAsyncCompletedEventArgs
	{
		/// <summary>Creates new instance of the <see cref="T:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs" /> with the specified parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="info">The <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object instance being used.</param>
		/// <param name="uri">The <see cref="T:System.Uri" /> this asynchronous operation is using.</param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> this asynchronous operation is using.</param>
		/// <param name="fileName">The file name this asynchronous operation is using.</param>
		/// <param name="error">Any error that occurred during the asynchronous operation.</param>
		/// <param name="cancelled">A value indicating whether the asynchronous operation was canceled.</param>
		/// <param name="userState">The optional user-supplied state object passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see>
		///       or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)">RasterCodecs.LoadAsync</see> method that initialized the construction of this object.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>.</example>
		// Token: 0x0600042E RID: 1070 RVA: 0x00003D58 File Offset: 0x00003158
		public CodecsGetInformationAsyncCompletedEventArgs(CodecsImageInfo info, Uri uri, Stream stream, string fileName, Exception error, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState) : base(uri, stream, fileName, error, cancelled, userState)
		{
			this._info = info;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00003DA0 File Offset: 0x000031A0
		private CodecsGetInformationAsyncCompletedEventArgs() : base(null, null, null, null, false, null)
		{
		}

		/// <summary>Gets the <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> class instance that contains the information about the image file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object that contains the information about the image file, or a null reference (Nothing in Visual Basic)
		///       if an error occured.</value>
		/// <remarks>
		///   <para>This property contains the information about the image file. This instance is the same
		///       object returned from the <see cref="M:Leadtools.Codecs.RasterCodecs.GetInformationAsync(System.String,System.Boolean,System.Int32,System.Object)">RasterCodecs.GetInformationAsync</see> method. While the asynchronous operation
		///       is running, the value of the <see cref="P:Leadtools.Codecs.CodecsImageInfo.IsLoading">CodecsImageInfo.IsLoading</see> will be <strong>true</strong> indicating that
		///       the object is being populated with the information and should not be used. Whe the asynchronous operation compelets, the
		///       <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see> event will fire and
		///       <see cref="P:Leadtools.Codecs.CodecsGetInformationAsyncCompletedEventArgs.Info">Info</see> will contain the final and ready to use object. If an error occurs,
		///       this property will be set to null and the object is disposed internally by the toolkit.</para>
		///   <para>When an error occur, either the <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Error">Error</see> property is not a null reference or
		///       the <see cref="P:System.ComponentModel.AsyncCompletedEventArgs.Cancelled">Cancelled</see> property is <strong>true</strong>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.GetInformationAsyncCompleted">RasterCodecs.GetInformationAsyncCompleted</see>.</example>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00003CD4 File Offset: 0x000030D4
		public CodecsImageInfo Info
		{
			get
			{
				return this._info;
			}
		}

		// Token: 0x0400062E RID: 1582
		private CodecsImageInfo _info;
	}
}
