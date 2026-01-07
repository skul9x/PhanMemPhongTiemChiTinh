using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	/// <summary>Represents a value which can either be a product or a comment.</summary>
	// Token: 0x0200002C RID: 44
	public class ProductInfoHeaderValue : ICloneable
	{
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.ProductHeaderValue" />.</returns>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000A648 File Offset: 0x00008848
		public ProductHeaderValue Product
		{
			get
			{
				return this.product;
			}
		}

		/// <returns>Returns <see cref="T:System.String" />.</returns>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000A650 File Offset: 0x00008850
		public string Comment
		{
			get
			{
				return this.comment;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> class.</summary>
		// Token: 0x06000286 RID: 646 RVA: 0x0000A658 File Offset: 0x00008858
		public ProductInfoHeaderValue(string productName, string productVersion) : this(new ProductHeaderValue(productName, productVersion))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> class.</summary>
		// Token: 0x06000287 RID: 647 RVA: 0x0000A667 File Offset: 0x00008867
		public ProductInfoHeaderValue(ProductHeaderValue product)
		{
			if (product == null)
			{
				throw new ArgumentNullException("product");
			}
			this.product = product;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> class.</summary>
		// Token: 0x06000288 RID: 648 RVA: 0x0000A684 File Offset: 0x00008884
		public ProductInfoHeaderValue(string comment)
		{
			HeaderUtilities.CheckValidComment(comment, "comment");
			this.comment = comment;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000A69E File Offset: 0x0000889E
		private ProductInfoHeaderValue(ProductInfoHeaderValue source)
		{
			this.product = source.product;
			this.comment = source.comment;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000A6BE File Offset: 0x000088BE
		private ProductInfoHeaderValue()
		{
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x0600028B RID: 651 RVA: 0x0000A6C6 File Offset: 0x000088C6
		public override string ToString()
		{
			if (this.product == null)
			{
				return this.comment;
			}
			return this.product.ToString();
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x0600028C RID: 652 RVA: 0x0000A6E4 File Offset: 0x000088E4
		public override bool Equals(object obj)
		{
			ProductInfoHeaderValue productInfoHeaderValue = obj as ProductInfoHeaderValue;
			if (productInfoHeaderValue == null)
			{
				return false;
			}
			if (this.product == null)
			{
				return string.CompareOrdinal(this.comment, productInfoHeaderValue.comment) == 0;
			}
			return this.product.Equals(productInfoHeaderValue.product);
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x0600028D RID: 653 RVA: 0x0000A72B File Offset: 0x0000892B
		public override int GetHashCode()
		{
			if (this.product == null)
			{
				return this.comment.GetHashCode();
			}
			return this.product.GetHashCode();
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" />.An <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents product info header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid product info header value information.</exception>
		// Token: 0x0600028E RID: 654 RVA: 0x0000A74C File Offset: 0x0000894C
		public static ProductInfoHeaderValue Parse(string input)
		{
			int num = 0;
			object obj = ProductInfoHeaderParser.SingleValueParser.ParseValue(input, null, ref num);
			if (num < input.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					input.Substring(num)
				}));
			}
			return (ProductInfoHeaderValue)obj;
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> version of the string.</param>
		// Token: 0x0600028F RID: 655 RVA: 0x0000A7A0 File Offset: 0x000089A0
		public static bool TryParse(string input, out ProductInfoHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (!ProductInfoHeaderParser.SingleValueParser.TryParseValue(input, null, ref num, out obj))
			{
				return false;
			}
			if (num < input.Length)
			{
				return false;
			}
			parsedValue = (ProductInfoHeaderValue)obj;
			return true;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000A7DC File Offset: 0x000089DC
		internal static int GetProductInfoLength(string input, int startIndex, out ProductInfoHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			string text = null;
			ProductHeaderValue productHeaderValue = null;
			int num2;
			if (input[startIndex] == '(')
			{
				int num = 0;
				if (HttpRuleParser.GetCommentLength(input, startIndex, out num) != HttpParseResult.Parsed)
				{
					return 0;
				}
				text = input.Substring(startIndex, num);
				num2 = startIndex + num;
				num2 += HttpRuleParser.GetWhitespaceLength(input, num2);
			}
			else
			{
				int productLength = ProductHeaderValue.GetProductLength(input, startIndex, out productHeaderValue);
				if (productLength == 0)
				{
					return 0;
				}
				num2 = startIndex + productLength;
			}
			parsedValue = new ProductInfoHeaderValue();
			parsedValue.product = productHeaderValue;
			parsedValue.comment = text;
			return num2 - startIndex;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.ProductInfoHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x06000291 RID: 657 RVA: 0x0000A868 File Offset: 0x00008A68
		object ICloneable.Clone()
		{
			return new ProductInfoHeaderValue(this);
		}

		// Token: 0x040000BA RID: 186
		private ProductHeaderValue product;

		// Token: 0x040000BB RID: 187
		private string comment;
	}
}
