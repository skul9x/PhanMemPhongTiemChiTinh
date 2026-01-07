using System;

namespace System
{
	/// <summary>Controls how URI information is escaped.</summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004A RID: 74
	[__DynamicallyInvokable]
	public enum UriFormat
	{
		/// <summary>Escaping is performed according to the rules in RFC 2396.</summary>
		// Token: 0x0400048E RID: 1166
		[__DynamicallyInvokable]
		UriEscaped = 1,
		/// <summary>No escaping is performed.</summary>
		// Token: 0x0400048F RID: 1167
		[__DynamicallyInvokable]
		Unescaped,
		/// <summary>Characters that have a reserved meaning in the requested URI components remain escaped. All others are not escaped. See Remarks.</summary>
		// Token: 0x04000490 RID: 1168
		[__DynamicallyInvokable]
		SafeUnescaped
	}
}
