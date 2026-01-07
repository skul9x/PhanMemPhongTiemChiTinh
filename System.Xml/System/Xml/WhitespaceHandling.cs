using System;

namespace System.Xml
{
	/// <summary>Specifies how white space is handled.</summary>
	// Token: 0x020000C3 RID: 195
	public enum WhitespaceHandling
	{
		/// <summary>Return Whitespace and SignificantWhitespace nodes. This is the default.</summary>
		// Token: 0x040002D7 RID: 727
		All,
		/// <summary>Return SignificantWhitespace nodes only.</summary>
		// Token: 0x040002D8 RID: 728
		Significant,
		/// <summary>Return no Whitespace and no SignificantWhitespace nodes.</summary>
		// Token: 0x040002D9 RID: 729
		None
	}
}
