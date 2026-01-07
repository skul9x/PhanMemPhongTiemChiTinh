using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace System.Net.Http
{
	/// <summary>Represents a stream provider that examines the headers provided by the MIME multipart parser as part of the MIME multipart extension methods (see <see cref="T:System.Net.Http.HttpContentMultipartExtensions" />) and decides what kind of stream to return for the body part to be written to.</summary>
	// Token: 0x02000012 RID: 18
	public abstract class MultipartStreamProvider
	{
		/// <summary>Gets or sets the contents for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</summary>
		/// <returns>The contents for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000041F8 File Offset: 0x000023F8
		public Collection<HttpContent> Contents
		{
			get
			{
				return this._contents;
			}
		}

		/// <summary>Gets the stream where to write the body part to. This method is called when a MIME multipart body part has been parsed.</summary>
		/// <returns>The <see cref="T:System.IO.Stream" /> instance where the message body part is written to.</returns>
		/// <param name="parent">The content of the HTTP.</param>
		/// <param name="headers">The header fields describing the body part.</param>
		// Token: 0x06000073 RID: 115
		public abstract Stream GetStream(HttpContent parent, HttpContentHeaders headers);

		/// <summary>Executes the post processing operation for this <see cref="T:System.Net.Http.MultipartStreamProvider" />.</summary>
		/// <returns>The asynchronous task for this operation.</returns>
		// Token: 0x06000074 RID: 116 RVA: 0x00004200 File Offset: 0x00002400
		public virtual Task ExecutePostProcessingAsync()
		{
			return TaskHelpers.Completed();
		}

		// Token: 0x04000016 RID: 22
		private Collection<HttpContent> _contents = new Collection<HttpContent>();
	}
}
