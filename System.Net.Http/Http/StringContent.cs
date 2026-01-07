using System;
using System.Net.Http.Headers;
using System.Text;

namespace System.Net.Http
{
	/// <summary>Provides HTTP content based on a string.</summary>
	// Token: 0x0200004D RID: 77
	public class StringContent : ByteArrayContent
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Net.Http.StringContent" /> class.</summary>
		/// <param name="content">The content used to initialize the <see cref="T:System.Net.Http.StringContent" />.</param>
		// Token: 0x06000429 RID: 1065 RVA: 0x00010978 File Offset: 0x0000EB78
		public StringContent(string content) : this(content, null, null)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.Http.StringContent" /> class.</summary>
		/// <param name="content">The content used to initialize the <see cref="T:System.Net.Http.StringContent" />.</param>
		/// <param name="encoding">The encoding to use for the content.</param>
		// Token: 0x0600042A RID: 1066 RVA: 0x00010983 File Offset: 0x0000EB83
		public StringContent(string content, Encoding encoding) : this(content, encoding, null)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.Http.StringContent" /> class.</summary>
		/// <param name="content">The content used to initialize the <see cref="T:System.Net.Http.StringContent" />.</param>
		/// <param name="encoding">The encoding to use for the content.</param>
		/// <param name="mediaType">The media type to use for the content.</param>
		// Token: 0x0600042B RID: 1067 RVA: 0x00010990 File Offset: 0x0000EB90
		public StringContent(string content, Encoding encoding, string mediaType) : base(StringContent.GetContentByteArray(content, encoding))
		{
			MediaTypeHeaderValue mediaTypeHeaderValue = new MediaTypeHeaderValue((mediaType == null) ? "text/plain" : mediaType);
			mediaTypeHeaderValue.CharSet = ((encoding == null) ? HttpContent.DefaultStringEncoding.WebName : encoding.WebName);
			base.Headers.ContentType = mediaTypeHeaderValue;
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000109E2 File Offset: 0x0000EBE2
		private static byte[] GetContentByteArray(string content, Encoding encoding)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (encoding == null)
			{
				encoding = HttpContent.DefaultStringEncoding;
			}
			return encoding.GetBytes(content);
		}

		// Token: 0x04000148 RID: 328
		private const string defaultMediaType = "text/plain";
	}
}
