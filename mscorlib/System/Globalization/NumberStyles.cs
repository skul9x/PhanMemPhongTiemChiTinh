using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	/// <summary>Determines the styles permitted in numeric string arguments that are passed to the Parse methods of the numeric base type classes.</summary>
	// Token: 0x020003AD RID: 941
	[Flags]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	[Serializable]
	public enum NumberStyles
	{
		/// <summary>Indicates that none of the bit styles are allowed.</summary>
		// Token: 0x040014B7 RID: 5303
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>Indicates that a leading white-space character must be ignored during parsing. Valid white-space characters have the Unicode values U+0009, U+000A, U+000B, U+000C, U+000D, and U+0020.</summary>
		// Token: 0x040014B8 RID: 5304
		[__DynamicallyInvokable]
		AllowLeadingWhite = 1,
		/// <summary>Indicates that trailing white-space character must be ignored during parsing. Valid white-space characters have the Unicode values U+0009, U+000A, U+000B, U+000C, U+000D, and U+0020.</summary>
		// Token: 0x040014B9 RID: 5305
		[__DynamicallyInvokable]
		AllowTrailingWhite = 2,
		/// <summary>Indicates that the numeric string can have a leading sign. Valid leading sign characters are determined by the <see cref="P:System.Globalization.NumberFormatInfo.PositiveSign" /> and <see cref="P:System.Globalization.NumberFormatInfo.NegativeSign" /> properties of <see cref="T:System.Globalization.NumberFormatInfo" />.</summary>
		// Token: 0x040014BA RID: 5306
		[__DynamicallyInvokable]
		AllowLeadingSign = 4,
		/// <summary>Indicates that the numeric string can have a trailing sign. Valid trailing sign characters are determined by the <see cref="P:System.Globalization.NumberFormatInfo.PositiveSign" /> and <see cref="P:System.Globalization.NumberFormatInfo.NegativeSign" /> properties of <see cref="T:System.Globalization.NumberFormatInfo" />.</summary>
		// Token: 0x040014BB RID: 5307
		[__DynamicallyInvokable]
		AllowTrailingSign = 8,
		/// <summary>Indicates that the numeric string can have one pair of parentheses enclosing the number.</summary>
		// Token: 0x040014BC RID: 5308
		[__DynamicallyInvokable]
		AllowParentheses = 16,
		/// <summary>Indicates that the numeric string can have a decimal point. Valid decimal point characters are determined by the <see cref="P:System.Globalization.NumberFormatInfo.NumberDecimalSeparator" /> and <see cref="P:System.Globalization.NumberFormatInfo.CurrencyDecimalSeparator" /> properties of <see cref="T:System.Globalization.NumberFormatInfo" />.</summary>
		// Token: 0x040014BD RID: 5309
		[__DynamicallyInvokable]
		AllowDecimalPoint = 32,
		/// <summary>Indicates that the numeric string can have group separators, for example, separating the hundreds from the thousands. Valid group separator characters are determined by the <see cref="P:System.Globalization.NumberFormatInfo.NumberGroupSeparator" /> and <see cref="P:System.Globalization.NumberFormatInfo.CurrencyGroupSeparator" /> properties of <see cref="T:System.Globalization.NumberFormatInfo" /> and the number of digits in each group is determined by the <see cref="P:System.Globalization.NumberFormatInfo.NumberGroupSizes" /> and <see cref="P:System.Globalization.NumberFormatInfo.CurrencyGroupSizes" /> properties of <see cref="T:System.Globalization.NumberFormatInfo" />.</summary>
		// Token: 0x040014BE RID: 5310
		[__DynamicallyInvokable]
		AllowThousands = 64,
		/// <summary>Indicates that the numeric string can be in exponential notation.</summary>
		// Token: 0x040014BF RID: 5311
		[__DynamicallyInvokable]
		AllowExponent = 128,
		/// <summary>Indicates that the numeric string is parsed as currency if it contains a currency symbol. Otherwise, it is parsed as a number. Valid currency symbols are determined by the <see cref="P:System.Globalization.NumberFormatInfo.CurrencySymbol" /> property of <see cref="T:System.Globalization.NumberFormatInfo" />.</summary>
		// Token: 0x040014C0 RID: 5312
		[__DynamicallyInvokable]
		AllowCurrencySymbol = 256,
		/// <summary>Indicates that the numeric string represents a hexadecimal value. Valid hexadecimal values include the numeric digits 0-9 and the hexadecimal digits A-F and a-f. Hexadecimal values can be left-padded with zeros. Strings parsed using this style are not permitted to be prefixed with "0x".</summary>
		// Token: 0x040014C1 RID: 5313
		[__DynamicallyInvokable]
		AllowHexSpecifier = 512,
		/// <summary>Indicates that the AllowLeadingWhite, AllowTrailingWhite, and AllowLeadingSign styles are used. This is a composite number style.</summary>
		// Token: 0x040014C2 RID: 5314
		[__DynamicallyInvokable]
		Integer = 7,
		/// <summary>Indicates that the AllowLeadingWhite, AllowTrailingWhite, and AllowHexSpecifier styles are used. This is a composite number style.</summary>
		// Token: 0x040014C3 RID: 5315
		[__DynamicallyInvokable]
		HexNumber = 515,
		/// <summary>Indicates that the AllowLeadingWhite, AllowTrailingWhite, AllowLeadingSign, AllowTrailingSign, AllowDecimalPoint, and AllowThousands styles are used. This is a composite number style.</summary>
		// Token: 0x040014C4 RID: 5316
		[__DynamicallyInvokable]
		Number = 111,
		/// <summary>Indicates that the AllowLeadingWhite, AllowTrailingWhite, AllowLeadingSign, AllowDecimalPoint, and AllowExponent styles are used. This is a composite number style.</summary>
		// Token: 0x040014C5 RID: 5317
		[__DynamicallyInvokable]
		Float = 167,
		/// <summary>Indicates that all styles, except AllowExponent and AllowHexSpecifier, are used. This is a composite number style.</summary>
		// Token: 0x040014C6 RID: 5318
		[__DynamicallyInvokable]
		Currency = 383,
		/// <summary>Indicates that all styles, except AllowHexSpecifier, are used. This is a composite number style.</summary>
		// Token: 0x040014C7 RID: 5319
		[__DynamicallyInvokable]
		Any = 511
	}
}
