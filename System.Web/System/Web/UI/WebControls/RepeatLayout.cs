using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the layout of items in a list control.</summary>
	// Token: 0x020004B9 RID: 1209
	public enum RepeatLayout
	{
		/// <summary>Items are displayed in a table.</summary>
		// Token: 0x0400237E RID: 9086
		Table,
		/// <summary>Items are displayed without a table structure. Rendered markup consists of a span element and items are separated by br elements.</summary>
		// Token: 0x0400237F RID: 9087
		Flow,
		/// <summary>Items are displayed without a table structure. Rendered markup consists of a ul element that contains li elements.</summary>
		// Token: 0x04002380 RID: 9088
		UnorderedList,
		/// <summary>Items are displayed without a table structure. Rendered markup consists of an ol element that contains li elements.</summary>
		// Token: 0x04002381 RID: 9089
		OrderedList
	}
}
