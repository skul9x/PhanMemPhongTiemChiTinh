using System;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a content-type header value with an additional quality.</summary>
	// Token: 0x02000026 RID: 38
	public sealed class MediaTypeWithQualityHeaderValue : MediaTypeHeaderValue, ICloneable
	{
		/// <returns>Returns <see cref="T:System.Double" />.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00009B0D File Offset: 0x00007D0D
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00009B1A File Offset: 0x00007D1A
		public double? Quality
		{
			get
			{
				return HeaderUtilities.GetQuality(base.Parameters);
			}
			set
			{
				HeaderUtilities.SetQuality(base.Parameters, value);
			}
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00009B28 File Offset: 0x00007D28
		internal MediaTypeWithQualityHeaderValue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> class.</summary>
		// Token: 0x06000241 RID: 577 RVA: 0x00009B30 File Offset: 0x00007D30
		public MediaTypeWithQualityHeaderValue(string mediaType) : base(mediaType)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> class.</summary>
		// Token: 0x06000242 RID: 578 RVA: 0x00009B39 File Offset: 0x00007D39
		public MediaTypeWithQualityHeaderValue(string mediaType, double quality) : base(mediaType)
		{
			this.Quality = new double?(quality);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00009B4E File Offset: 0x00007D4E
		private MediaTypeWithQualityHeaderValue(MediaTypeWithQualityHeaderValue source) : base(source)
		{
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x06000244 RID: 580 RVA: 0x00009B57 File Offset: 0x00007D57
		object ICloneable.Clone()
		{
			return new MediaTypeWithQualityHeaderValue(this);
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" />.An <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents media type with quality header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid media type with quality header value information.</exception>
		// Token: 0x06000245 RID: 581 RVA: 0x00009B60 File Offset: 0x00007D60
		public new static MediaTypeWithQualityHeaderValue Parse(string input)
		{
			int num = 0;
			return (MediaTypeWithQualityHeaderValue)MediaTypeHeaderParser.SingleValueWithQualityParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.MediaTypeWithQualityHeaderValue" /> version of the string.</param>
		// Token: 0x06000246 RID: 582 RVA: 0x00009B84 File Offset: 0x00007D84
		public static bool TryParse(string input, out MediaTypeWithQualityHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (MediaTypeHeaderParser.SingleValueWithQualityParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (MediaTypeWithQualityHeaderValue)obj;
				return true;
			}
			return false;
		}
	}
}
