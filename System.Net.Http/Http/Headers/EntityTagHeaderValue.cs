using System;

namespace System.Net.Http.Headers
{
	/// <summary>Represents an entity-tag header value.</summary>
	// Token: 0x02000016 RID: 22
	public class EntityTagHeaderValue : ICloneable
	{
		/// <summary>Gets the opaque quoted string. </summary>
		/// <returns>Returns <see cref="T:System.String" />.An opaque quoted string.</returns>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00005CCB File Offset: 0x00003ECB
		public string Tag
		{
			get
			{
				return this.tag;
			}
		}

		/// <summary>Gets whether the entity-tag is prefaced by a weakness indicator.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the entity-tag is prefaced by a weakness indicator; otherwise, false.</returns>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00005CD3 File Offset: 0x00003ED3
		public bool IsWeak
		{
			get
			{
				return this.isWeak;
			}
		}

		/// <summary>Gets the entity-tag header value.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" />.</returns>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00005CDB File Offset: 0x00003EDB
		public static EntityTagHeaderValue Any
		{
			get
			{
				if (EntityTagHeaderValue.any == null)
				{
					EntityTagHeaderValue.any = new EntityTagHeaderValue();
					EntityTagHeaderValue.any.tag = "*";
					EntityTagHeaderValue.any.isWeak = false;
				}
				return EntityTagHeaderValue.any;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> class.</summary>
		/// <param name="tag">A string that contains an <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" />.</param>
		// Token: 0x06000120 RID: 288 RVA: 0x00005D0D File Offset: 0x00003F0D
		public EntityTagHeaderValue(string tag) : this(tag, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> class.</summary>
		/// <param name="tag">A string that contains an  <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" />.</param>
		/// <param name="isWeak">A value that indicates if this entity-tag header is a weak validator. If the entity-tag header is weak validator, then <paramref name="isWeak" /> should be set to true. If the entity-tag header is a strong validator, then <paramref name="isWeak" /> should be set to false.</param>
		// Token: 0x06000121 RID: 289 RVA: 0x00005D18 File Offset: 0x00003F18
		public EntityTagHeaderValue(string tag, bool isWeak)
		{
			if (string.IsNullOrEmpty(tag))
			{
				throw new ArgumentException(SR.net_http_argument_empty_string, "tag");
			}
			int num = 0;
			if (HttpRuleParser.GetQuotedStringLength(tag, 0, out num) != HttpParseResult.Parsed || num != tag.Length)
			{
				throw new FormatException(SR.net_http_headers_invalid_etag_name);
			}
			this.tag = tag;
			this.isWeak = isWeak;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005D72 File Offset: 0x00003F72
		private EntityTagHeaderValue(EntityTagHeaderValue source)
		{
			this.tag = source.tag;
			this.isWeak = source.isWeak;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005D92 File Offset: 0x00003F92
		private EntityTagHeaderValue()
		{
		}

		/// <summary>Returns a string that represents the current <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.String" />.A string that represents the current object.</returns>
		// Token: 0x06000124 RID: 292 RVA: 0x00005D9A File Offset: 0x00003F9A
		public override string ToString()
		{
			if (this.isWeak)
			{
				return "W/" + this.tag;
			}
			return this.tag;
		}

		/// <summary>Determines whether the specified <see cref="T:System.Object" /> is equal to the current <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if the specified <see cref="T:System.Object" /> is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x06000125 RID: 293 RVA: 0x00005DBC File Offset: 0x00003FBC
		public override bool Equals(object obj)
		{
			EntityTagHeaderValue entityTagHeaderValue = obj as EntityTagHeaderValue;
			return entityTagHeaderValue != null && this.isWeak == entityTagHeaderValue.isWeak && string.CompareOrdinal(this.tag, entityTagHeaderValue.tag) == 0;
		}

		/// <summary>Serves as a hash function for an <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> object.</summary>
		/// <returns>Returns <see cref="T:System.Int32" />.A hash code for the current object.</returns>
		// Token: 0x06000126 RID: 294 RVA: 0x00005DF9 File Offset: 0x00003FF9
		public override int GetHashCode()
		{
			return this.tag.GetHashCode() ^ this.isWeak.GetHashCode();
		}

		/// <summary>Converts a string to an <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" />.An <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> instance.</returns>
		/// <param name="input">A string that represents entity tag header value information.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="input" /> is a null reference.</exception>
		/// <exception cref="T:System.FormatException">
		///   <paramref name="input" /> is not valid entity tag header value information.</exception>
		// Token: 0x06000127 RID: 295 RVA: 0x00005E14 File Offset: 0x00004014
		public static EntityTagHeaderValue Parse(string input)
		{
			int num = 0;
			return (EntityTagHeaderValue)GenericHeaderParser.SingleValueEntityTagParser.ParseValue(input, null, ref num);
		}

		/// <summary>Determines whether a string is valid <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> information.</summary>
		/// <returns>Returns <see cref="T:System.Boolean" />.true if <paramref name="input" /> is valid <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> information; otherwise, false.</returns>
		/// <param name="input">The string to validate.</param>
		/// <param name="parsedValue">The <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> version of the string.</param>
		// Token: 0x06000128 RID: 296 RVA: 0x00005E38 File Offset: 0x00004038
		public static bool TryParse(string input, out EntityTagHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (GenericHeaderParser.SingleValueEntityTagParser.TryParseValue(input, null, ref num, out obj))
			{
				parsedValue = (EntityTagHeaderValue)obj;
				return true;
			}
			return false;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005E68 File Offset: 0x00004068
		internal static int GetEntityTagLength(string input, int startIndex, out EntityTagHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			bool flag = false;
			int num = startIndex;
			char c = input[startIndex];
			if (c == '*')
			{
				parsedValue = EntityTagHeaderValue.Any;
				num++;
			}
			else
			{
				if (c == 'W' || c == 'w')
				{
					num++;
					if (num + 2 >= input.Length || input[num] != '/')
					{
						return 0;
					}
					flag = true;
					num++;
					num += HttpRuleParser.GetWhitespaceLength(input, num);
				}
				int startIndex2 = num;
				int num2 = 0;
				if (HttpRuleParser.GetQuotedStringLength(input, num, out num2) != HttpParseResult.Parsed)
				{
					return 0;
				}
				parsedValue = new EntityTagHeaderValue();
				if (num2 == input.Length)
				{
					parsedValue.tag = input;
					parsedValue.isWeak = false;
				}
				else
				{
					parsedValue.tag = input.Substring(startIndex2, num2);
					parsedValue.isWeak = flag;
				}
				num += num2;
			}
			num += HttpRuleParser.GetWhitespaceLength(input, num);
			return num - startIndex;
		}

		/// <summary>Creates a new object that is a copy of the current <see cref="T:System.Net.Http.Headers.EntityTagHeaderValue" /> instance.</summary>
		/// <returns>Returns <see cref="T:System.Object" />.A copy of the current instance.</returns>
		// Token: 0x0600012A RID: 298 RVA: 0x00005F41 File Offset: 0x00004141
		object ICloneable.Clone()
		{
			if (this == EntityTagHeaderValue.any)
			{
				return EntityTagHeaderValue.any;
			}
			return new EntityTagHeaderValue(this);
		}

		// Token: 0x0400004C RID: 76
		private static EntityTagHeaderValue any;

		// Token: 0x0400004D RID: 77
		private string tag;

		// Token: 0x0400004E RID: 78
		private bool isWeak;
	}
}
