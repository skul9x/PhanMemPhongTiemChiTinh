using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net.Http.Formatting.Internal;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary> An <see cref="T:System.Net.Http.IMultipartStreamProvider" /> suited for use with HTML file uploads for writing file  content to a <see cref="T:System.IO.FileStream" />. The stream provider looks at the &lt;b&gt;Content-Disposition&lt;/b&gt; header  field and determines an output <see cref="T:System.IO.Stream" /> based on the presence of a &lt;b&gt;filename&lt;/b&gt; parameter. If a &lt;b&gt;filename&lt;/b&gt; parameter is present in the &lt;b&gt;Content-Disposition&lt;/b&gt; header field then the body  part is written to a <see cref="T:System.IO.FileStream" />, otherwise it is written to a <see cref="T:System.IO.MemoryStream" />. This makes it convenient to process MIME Multipart HTML Form data which is a combination of form  data and file content. </summary>
	// Token: 0x02000066 RID: 102
	public class MultipartFormDataStreamProvider : MultipartFileStreamProvider
	{
		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.MultipartFormDataStreamProvider" /> class. </summary>
		/// <param name="rootPath">The root path where the content of MIME multipart body parts are written to.</param>
		// Token: 0x06000302 RID: 770 RVA: 0x0000DCCB File Offset: 0x0000BECB
		public MultipartFormDataStreamProvider(string rootPath) : base(rootPath)
		{
		}

		/// <summary> Initializes a new instance of the <see cref="T:System.Net.Http.MultipartFormDataStreamProvider" /> class. </summary>
		/// <param name="rootPath">The root path where the content of MIME multipart body parts are written to.</param>
		/// <param name="bufferSize">The number of bytes buffered for writes to the file.</param>
		// Token: 0x06000303 RID: 771 RVA: 0x0000DCEA File Offset: 0x0000BEEA
		public MultipartFormDataStreamProvider(string rootPath, int bufferSize) : base(rootPath, bufferSize)
		{
		}

		/// <summary>Gets a <see cref="T:System.Collections.Specialized.NameValueCollection" /> of form data passed as part of the multipart form data.</summary>
		/// <returns>The <see cref="T:System.Collections.Specialized.NameValueCollection" /> of form data.</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000DD0A File Offset: 0x0000BF0A
		public NameValueCollection FormData
		{
			get
			{
				return this._formData;
			}
		}

		/// <returns>The <see cref="T:System.IO.Stream" /> instance where the message body part is written.</returns>
		/// <param name="parent">The HTTP content that contains this body part.</param>
		/// <param name="headers">Header fields describing the body part.</param>
		// Token: 0x06000305 RID: 773 RVA: 0x0000DD14 File Offset: 0x0000BF14
		public override Stream GetStream(HttpContent parent, HttpContentHeaders headers)
		{
			if (parent == null)
			{
				throw Error.ArgumentNull("parent");
			}
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			ContentDispositionHeaderValue contentDisposition = headers.ContentDisposition;
			if (contentDisposition == null)
			{
				throw Error.InvalidOperation(Resources.MultipartFormDataStreamProviderNoContentDisposition, new object[]
				{
					"Content-Disposition"
				});
			}
			if (!string.IsNullOrEmpty(contentDisposition.FileName))
			{
				this._isFormData.Add(false);
				return base.GetStream(parent, headers);
			}
			this._isFormData.Add(true);
			return new MemoryStream();
		}

		/// <summary>Reads the non-file contents as form data</summary>
		/// <returns>A task that represents the asynchronous operation.</returns>
		// Token: 0x06000306 RID: 774 RVA: 0x0000DE28 File Offset: 0x0000C028
		public override Task ExecutePostProcessingAsync()
		{
			IEnumerable<Task> asyncIterator = base.Contents.Where((HttpContent content, int index) => this._isFormData[index]).Select(delegate(HttpContent formContent)
			{
				ContentDispositionHeaderValue contentDisposition = formContent.Headers.ContentDisposition;
				string formFieldName = FormattingUtilities.UnquoteToken(contentDisposition.Name) ?? string.Empty;
				bool runSynchronously = true;
				return formContent.ReadAsStringAsync().Then(delegate(string formFieldValue)
				{
					this.FormData.Add(formFieldName, formFieldValue);
				}, default(CancellationToken), runSynchronously);
			});
			return TaskHelpers.Iterate(asyncIterator, default(CancellationToken), true);
		}

		// Token: 0x0400016E RID: 366
		private NameValueCollection _formData = HttpValueCollection.Create();

		// Token: 0x0400016F RID: 367
		private Collection<bool> _isFormData = new Collection<bool>();
	}
}
