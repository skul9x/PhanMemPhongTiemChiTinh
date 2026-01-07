using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates which type of conversion to perform when calling the StrConv function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004D RID: 77
	[Flags]
	public enum VbStrConv
	{
		/// <summary>
		///               Performs no conversion.
		///           </summary>
		// Token: 0x040001D3 RID: 467
		None = 0,
		/// <summary>
		///               Converts the string to uppercase characters. This member is equivalent to the Visual Basic constant vbUpperCase.
		///           </summary>
		// Token: 0x040001D4 RID: 468
		Uppercase = 1,
		/// <summary>
		///               Converts the string to lowercase characters. This member is equivalent to the Visual Basic constant vbLowerCase.
		///           </summary>
		// Token: 0x040001D5 RID: 469
		Lowercase = 2,
		/// <summary>
		///               Converts the first letter of every word in the string to uppercase. This member is equivalent to the Visual Basic constant vbProperCase.
		///           </summary>
		// Token: 0x040001D6 RID: 470
		ProperCase = 3,
		/// <summary>
		///               Converts narrow (single-byte) characters in the string to wide (double-byte) characters. Applies to Asian locales. This member is equivalent to the Visual Basic constant vbWide.
		///           </summary>
		// Token: 0x040001D7 RID: 471
		Wide = 4,
		/// <summary>
		///               Converts wide (double-byte) characters in the string to narrow (single-byte) characters. Applies to Asian locales. This member is equivalent to the Visual Basic constant vbNarrow.
		///           </summary>
		// Token: 0x040001D8 RID: 472
		Narrow = 8,
		/// <summary>
		///               Converts Hiragana characters in the string to Katakana characters. Applies to Japanese locale only. This member is equivalent to the Visual Basic constant vbKatakana.
		///           </summary>
		// Token: 0x040001D9 RID: 473
		Katakana = 16,
		/// <summary>
		///               Converts Katakana characters in the string to Hiragana characters. Applies to Japanese locale only. This member is equivalent to the Visual Basic constant vbHiragana.
		///           </summary>
		// Token: 0x040001DA RID: 474
		Hiragana = 32,
		/// <summary>
		///               Converts the string to Simplified Chinese characters. This member is equivalent to the Visual Basic constant vbSimplifiedChinese.
		///           </summary>
		// Token: 0x040001DB RID: 475
		SimplifiedChinese = 256,
		/// <summary>
		///               Converts the string to Traditional Chinese characters. This member is equivalent to the Visual Basic constant vbTraditionalChinese.
		///           </summary>
		// Token: 0x040001DC RID: 476
		TraditionalChinese = 512,
		/// <summary>
		///               Converts the string from file system rules for casing to linguistic rules. This member is equivalent to the Visual Basic constant vbLinguisticCasing.
		///           </summary>
		// Token: 0x040001DD RID: 477
		LinguisticCasing = 1024
	}
}
