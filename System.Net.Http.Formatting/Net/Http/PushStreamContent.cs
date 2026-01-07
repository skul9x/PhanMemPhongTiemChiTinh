using System;
using System.IO;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Net.Http.Internal;
using System.Threading.Tasks;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Enables scenarios where a data producer wants to write directly (either synchronously or asynchronously) using a stream.</summary>
	// Token: 0x02000015 RID: 21
	public class PushStreamContent : HttpContent
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.PushStreamContent" /> class.</summary>
		/// <param name="onStreamAvailable">An action that is called when an output stream is available, allowing the action to write to it directly. </param>
		// Token: 0x0600007F RID: 127 RVA: 0x000043BC File Offset: 0x000025BC
		public PushStreamContent(Action<Stream, HttpContent, TransportContext> onStreamAvailable) : this(onStreamAvailable, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.PushStreamContent" /> class.</summary>
		/// <param name="onStreamAvailable">An action that is called when an output stream is available, allowing the action to write to it directly.</param>
		/// <param name="mediaType">The media type.</param>
		// Token: 0x06000080 RID: 128 RVA: 0x000043C6 File Offset: 0x000025C6
		public PushStreamContent(Action<Stream, HttpContent, TransportContext> onStreamAvailable, string mediaType) : this(onStreamAvailable, new MediaTypeHeaderValue(mediaType))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.PushStreamContent" /> class.</summary>
		/// <param name="onStreamAvailable">An action that is called when an output stream is available, allowing the action to write to it directly.</param>
		/// <param name="mediaType">The media type.</param>
		// Token: 0x06000081 RID: 129 RVA: 0x000043D5 File Offset: 0x000025D5
		public PushStreamContent(Action<Stream, HttpContent, TransportContext> onStreamAvailable, MediaTypeHeaderValue mediaType)
		{
			if (onStreamAvailable == null)
			{
				throw Error.ArgumentNull("onStreamAvailable");
			}
			this._onStreamAvailable = onStreamAvailable;
			base.Headers.ContentType = (mediaType ?? MediaTypeConstants.ApplicationOctetStreamMediaType);
		}

		/// <summary>Asynchronously serializes the push content into stream.</summary>
		/// <returns>The serialized push content.</returns>
		/// <param name="stream">The stream where the push content will be serialized.</param>
		/// <param name="context">The context.</param>
		// Token: 0x06000082 RID: 130 RVA: 0x00004408 File Offset: 0x00002608
		protected override Task SerializeToStreamAsync(Stream stream, TransportContext context)
		{
			TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
			try
			{
				Stream arg = new PushStreamContent.CompleteTaskOnCloseStream(stream, taskCompletionSource);
				this._onStreamAvailable(arg, this, context);
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
			}
			return taskCompletionSource.Task;
		}

		/// <summary>Determines whether the stream content has a valid length in bytes.</summary>
		/// <returns>true if length is a valid length; otherwise, false.</returns>
		/// <param name="length">The length in bytes of the stream content.</param>
		// Token: 0x06000083 RID: 131 RVA: 0x00004454 File Offset: 0x00002654
		protected override bool TryComputeLength(out long length)
		{
			length = -1L;
			return false;
		}

		// Token: 0x0400001E RID: 30
		private readonly Action<Stream, HttpContent, TransportContext> _onStreamAvailable;

		// Token: 0x02000017 RID: 23
		internal class CompleteTaskOnCloseStream : DelegatingStream
		{
			// Token: 0x0600009D RID: 157 RVA: 0x000045D2 File Offset: 0x000027D2
			public CompleteTaskOnCloseStream(Stream innerStream, TaskCompletionSource<bool> serializeToStreamTask) : base(innerStream)
			{
				this._serializeToStreamTask = serializeToStreamTask;
			}

			// Token: 0x0600009E RID: 158 RVA: 0x000045E2 File Offset: 0x000027E2
			public override void Close()
			{
				this._serializeToStreamTask.TrySetResult(true);
			}

			// Token: 0x04000020 RID: 32
			private TaskCompletionSource<bool> _serializeToStreamTask;
		}
	}
}
