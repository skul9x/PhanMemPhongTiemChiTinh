using System;

namespace System.Web.Http.Filters
{
	/// <summary>Specifies a server-side component that is used by the indexing system to index documents that have the file format associated with the IFilter.</summary>
	// Token: 0x0200004F RID: 79
	public interface IFilter
	{
		/// <summary>Gets or sets a value indicating whether more than one instance of the indicated attribute can be specified for a single program element.</summary>
		/// <returns>true if more than one instance is allowed to be specified; otherwise, false. The default is false.</returns>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C6 RID: 454
		bool AllowMultiple { get; }
	}
}
