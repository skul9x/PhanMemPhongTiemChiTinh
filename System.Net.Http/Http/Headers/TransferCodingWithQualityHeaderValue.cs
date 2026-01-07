using System;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a transfer-coding header value with optional quality.</summary>
	// Token: 0x02000035 RID: 53
	public sealed class TransferCodingWithQualityHeaderValue : TransferCodingHeaderValue, ICloneable
	{
		/// <returns>Returns <see cref="T:System.Double" />.</returns>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000BBAA File Offset: 0x00009DAA
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000BBB7 File Offset: 0x00009DB7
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

		// Token: 0x060002E9 RID: 745 RVA: 0x0000BBC5 File Offset: 0x00009DC5
		internal TransferCodingWithQualityHeaderValue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> class.</summary>
		// Token: 0x060002EA RID: 746 RVA: 0x0000BBCD File Offset: 0x00009DCD
		public TransferCodingWithQualityHeaderValue(string value) : base(value)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> class.</summary>
		// Token: 0x060002EB RID: 747 RVA: 0x0000BBD6 File Offset: 0x00009DD6
		public TransferCodingWithQualityHeaderValue(string value, double quality) : base(value)
		{
			this.Quality = new double?(quality);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000BBEB File Offset: 0x00009DEB
		private TransferCodingWithQualityHeaderValue(TransferCodingWithQualityHeaderValue source) : base(source)
		{
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x060002ED RID: 749 RVA: 0x0000BBF4 File Offset: 0x00009DF4
		object ICloneable.Clone()
		{
			return new TransferCodingWithQualityHeaderValue(this);
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" />.An <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents transfer-coding value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid transfer-coding with quality header value information.</exception>
		// Token: 0x060002EE RID: 750 RVA: 0x0000BBFC File Offset: 0x00009DFC
		public new static TransferCodingWithQualityHeaderValue Parse(string input)
		{
			int num = 0;
			return (TransferCodingWithQualityHeaderValue)TransferCodingHeaderParser.SingleValueWithQualityParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.TransferCodingWithQualityHeaderValue" /> version of the string.</param>
		// Token: 0x060002EF RID: 751 RVA: 0x0000BC20 File Offset: 0x00009E20
		public static bool TryParse(string input, out TransferCodingWithQualityHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (TransferCodingHeaderParser.SingleValueWithQualityParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (TransferCodingWithQualityHeaderValue)obj;
				return true;
			}
			return false;
		}
	}
}
