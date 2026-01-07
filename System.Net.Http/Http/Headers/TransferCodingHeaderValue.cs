using System;
using System.Collections.Generic;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a transfer-coding header value.</summary>
	// Token: 0x02000034 RID: 52
	public class TransferCodingHeaderValue : ICloneable
	{
		/// <summary>Gets the transfer-coding value.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The transfer-coding value.</returns>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000B971 File Offset: 0x00009B71
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>Gets the transfer-coding parameters.</summary>
		/// <returns>Returns <see cref="T:System.Collections.Generic.ICollection`1" />.The transfer-coding parameters.</returns>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000B979 File Offset: 0x00009B79
		public ICollection<NameValueHeaderValue> Parameters
		{
			get
			{
				if (this.parameters == null)
				{
					this.parameters = new ObjectCollection<NameValueHeaderValue>();
				}
				return this.parameters;
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000B994 File Offset: 0x00009B94
		internal TransferCodingHeaderValue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> class.</summary>
		// Token: 0x060002DE RID: 734 RVA: 0x0000B99C File Offset: 0x00009B9C
		protected TransferCodingHeaderValue(TransferCodingHeaderValue source)
		{
			this.value = source.value;
			if (source.parameters != null)
			{
				foreach (NameValueHeaderValue nameValueHeaderValue in source.parameters)
				{
					this.Parameters.Add((NameValueHeaderValue)((ICloneable)nameValueHeaderValue).Clone());
				}
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> class.</summary>
		// Token: 0x060002DF RID: 735 RVA: 0x0000BA14 File Offset: 0x00009C14
		public TransferCodingHeaderValue(string value)
		{
			HeaderUtilities.CheckValidToken(value, "value");
			this.value = value;
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" />.An <see cref="T:System.Net.Http.Headers.AuthenticationHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents transfer-coding header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid transfer-coding header value information.</exception>
		// Token: 0x060002E0 RID: 736 RVA: 0x0000BA30 File Offset: 0x00009C30
		public static TransferCodingHeaderValue Parse(string input)
		{
			int num = 0;
			return (TransferCodingHeaderValue)TransferCodingHeaderParser.SingleValueParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> version of the string.</param>
		// Token: 0x060002E1 RID: 737 RVA: 0x0000BA54 File Offset: 0x00009C54
		public static bool TryParse(string input, out TransferCodingHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (TransferCodingHeaderParser.SingleValueParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (TransferCodingHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000BA84 File Offset: 0x00009C84
		internal static int GetTransferCodingLength(string input, int startIndex, Func<TransferCodingHeaderValue> transferCodingCreator, out TransferCodingHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			int tokenLength = HttpRuleParser.GetTokenLength(input, startIndex);
			if (tokenLength == 0)
			{
				return 0;
			}
			string text = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			TransferCodingHeaderValue transferCodingHeaderValue;
			if (num >= input.Length || input[num] != ';')
			{
				transferCodingHeaderValue = transferCodingCreator();
				transferCodingHeaderValue.value = text;
				parsedValue = transferCodingHeaderValue;
				return num - startIndex;
			}
			transferCodingHeaderValue = transferCodingCreator();
			transferCodingHeaderValue.value = text;
			num++;
			int nameValueListLength = NameValueHeaderValue.GetNameValueListLength(input, num, ';', transferCodingHeaderValue.Parameters);
			if (nameValueListLength == 0)
			{
				return 0;
			}
			parsedValue = transferCodingHeaderValue;
			return num + nameValueListLength - startIndex;
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x060002E3 RID: 739 RVA: 0x0000BB28 File Offset: 0x00009D28
		public override string ToString()
		{
			return this.value + NameValueHeaderValue.ToString(this.parameters, ';', true);
		}

		/// <summary>Determines whether the specified Object is equal to the current <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x060002E4 RID: 740 RVA: 0x0000BB44 File Offset: 0x00009D44
		public override bool Equals(object obj)
		{
			TransferCodingHeaderValue transferCodingHeaderValue = obj as TransferCodingHeaderValue;
			return transferCodingHeaderValue != null && string.Compare(this.value, transferCodingHeaderValue.value, StringComparison.OrdinalIgnoreCase) == 0 && HeaderUtilities.AreEqualCollections<NameValueHeaderValue>(this.parameters, transferCodingHeaderValue.parameters);
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000BB84 File Offset: 0x00009D84
		public override int GetHashCode()
		{
			return this.value.ToLowerInvariant().GetHashCode() ^ NameValueHeaderValue.GetHashCode(this.parameters);
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.TransferCodingHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x060002E6 RID: 742 RVA: 0x0000BBA2 File Offset: 0x00009DA2
		object ICloneable.Clone()
		{
			return new TransferCodingHeaderValue(this);
		}

		// Token: 0x040000CC RID: 204
		private ICollection<NameValueHeaderValue> parameters;

		// Token: 0x040000CD RID: 205
		private string value;
	}
}
