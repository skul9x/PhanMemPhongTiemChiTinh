using System;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a product token in header value.</summary>
	// Token: 0x0200002A RID: 42
	public class ProductHeaderValue : ICloneable
	{
		/// <summary>Gets the name of the product token.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The name of the product token.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000A37B File Offset: 0x0000857B
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the version of the product token.</summary>
		/// <returns>Returns <see cref="T:System.String" />.The version of the product token. </returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000A383 File Offset: 0x00008583
		public string Version
		{
			get
			{
				return this.version;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> class.</summary>
		// Token: 0x06000276 RID: 630 RVA: 0x0000A38B File Offset: 0x0000858B
		public ProductHeaderValue(string name) : this(name, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> class.</summary>
		// Token: 0x06000277 RID: 631 RVA: 0x0000A395 File Offset: 0x00008595
		public ProductHeaderValue(string name, string version)
		{
			HeaderUtilities.CheckValidToken(name, "name");
			if (!string.IsNullOrEmpty(version))
			{
				HeaderUtilities.CheckValidToken(version, "version");
				this.version = version;
			}
			this.name = name;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000A3C9 File Offset: 0x000085C9
		private ProductHeaderValue(ProductHeaderValue source)
		{
			this.name = source.name;
			this.version = source.version;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000A3E9 File Offset: 0x000085E9
		private ProductHeaderValue()
		{
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x0600027A RID: 634 RVA: 0x0000A3F1 File Offset: 0x000085F1
		public override string ToString()
		{
			if (string.IsNullOrEmpty(this.version))
			{
				return this.name;
			}
			return this.name + "/" + this.version;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x0600027B RID: 635 RVA: 0x0000A420 File Offset: 0x00008620
		public override bool Equals(object obj)
		{
			ProductHeaderValue productHeaderValue = obj as ProductHeaderValue;
			return productHeaderValue != null && string.Compare(this.name, productHeaderValue.name, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.version, productHeaderValue.version, StringComparison.OrdinalIgnoreCase) == 0;
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x0600027C RID: 636 RVA: 0x0000A464 File Offset: 0x00008664
		public override int GetHashCode()
		{
			int num = this.name.ToLowerInvariant().GetHashCode();
			if (!string.IsNullOrEmpty(this.version))
			{
				num ^= this.version.ToLowerInvariant().GetHashCode();
			}
			return num;
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.ProductHeaderValue" />.An <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents product header value information.</param>
		// Token: 0x0600027D RID: 637 RVA: 0x0000A4A4 File Offset: 0x000086A4
		public static ProductHeaderValue Parse(string input)
		{
			int num = 0;
			return (ProductHeaderValue)GenericHeaderParser.SingleValueProductParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> version of the string.</param>
		// Token: 0x0600027E RID: 638 RVA: 0x0000A4C8 File Offset: 0x000086C8
		public static bool TryParse(string input, out ProductHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueProductParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (ProductHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000A4F8 File Offset: 0x000086F8
		internal static int GetProductLength(string input, int startIndex, out ProductHeaderValue parsedValue)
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
			ProductHeaderValue productHeaderValue = new ProductHeaderValue();
			productHeaderValue.name = input.Substring(startIndex, tokenLength);
			int num = startIndex + tokenLength;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			if (num == input.Length || input[num] != '/')
			{
				parsedValue = productHeaderValue;
				return num - startIndex;
			}
			num++;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			int tokenLength2 = HttpRuleParser.GetTokenLength(input, num);
			if (tokenLength2 == 0)
			{
				return 0;
			}
			productHeaderValue.version = input.Substring(num, tokenLength2);
			num += tokenLength2;
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			parsedValue = productHeaderValue;
			return num - startIndex;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.ProductHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x06000280 RID: 640 RVA: 0x0000A5A2 File Offset: 0x000087A2
		object ICloneable.Clone()
		{
			return new ProductHeaderValue(this);
		}

		// Token: 0x040000B5 RID: 181
		private string name;

		// Token: 0x040000B6 RID: 182
		private string version;
	}
}
