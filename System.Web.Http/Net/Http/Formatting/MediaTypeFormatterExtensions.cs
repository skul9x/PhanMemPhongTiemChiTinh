using System;
using System.ComponentModel;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting
{
	/// <summary>Represents extensions for adding <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> items to a <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" />. </summary>
	// Token: 0x0200007B RID: 123
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class MediaTypeFormatterExtensions
	{
		/// <summary> Updates the given formatter's set of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with <see cref="T:System.Uri" />s ending with the given uriPathExtension. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.UriPathExtensionMapping" /> item.</param>
		/// <param name="uriPathExtension">The string of the <see cref="T:System.Uri" /> path extension.</param>
		/// <param name="mediaType">The <see cref="T:System.Net.Http.Headers.MediaTypeHeaderValue" /> to associate with <see cref="T:System.Uri" />s ending with uriPathExtension.</param>
		// Token: 0x060002A0 RID: 672 RVA: 0x0000B82C File Offset: 0x00009A2C
		public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}

		/// <summary> Updates the given formatter's set of <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" /> elements so that it associates the mediaType with <see cref="T:System.Uri" />s ending with the given uriPathExtension. </summary>
		/// <param name="formatter">The <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> to receive the new <see cref="T:System.Net.Http.Formatting.UriPathExtensionMapping" /> item.</param>
		/// <param name="uriPathExtension">The string of the <see cref="T:System.Uri" /> path extension.</param>
		/// <param name="mediaType">The string media type to associate with <see cref="T:System.Uri" />s ending with uriPathExtension.</param>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000B85C File Offset: 0x00009A5C
		public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, string mediaType)
		{
			if (formatter == null)
			{
				throw new ArgumentNullException("formatter");
			}
			UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
			formatter.MediaTypeMappings.Add(item);
		}
	}
}
