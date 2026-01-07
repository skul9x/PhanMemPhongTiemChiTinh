using System;

namespace System.Web.Http
{
	/// <summary>The <see cref="T:System.Web.Http.RouteParameter" /> class can be used to indicate properties about a route parameter (the literals and placeholders  located within segments of a <see cref="M:IHttpRoute.RouteTemplate" />).  It can for example be used to indicate that a route parameter is optional. </summary>
	// Token: 0x0200006D RID: 109
	public sealed class RouteParameter
	{
		// Token: 0x06000251 RID: 593 RVA: 0x00009DBA File Offset: 0x00007FBA
		private RouteParameter()
		{
		}

		/// <summary>Returns a <see cref="T:System.String" /> that represents this instance.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents this instance.</returns>
		// Token: 0x06000252 RID: 594 RVA: 0x00009DC2 File Offset: 0x00007FC2
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>An optional parameter.</summary>
		// Token: 0x040000A7 RID: 167
		public static readonly RouteParameter Optional = new RouteParameter();
	}
}
