using System;

namespace SubSonic
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200000C RID: 12
	public class Delete : SqlQuery
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Delete" /> class.
		/// </summary>
		// Token: 0x06000195 RID: 405 RVA: 0x000097CE File Offset: 0x000079CE
		public Delete()
		{
			this.QueryCommandType = SqlQuery.QueryType.Delete;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Delete" /> class.
		/// </summary>
		/// <param name="providerName">Name of the provider.</param>
		// Token: 0x06000196 RID: 406 RVA: 0x000097DD File Offset: 0x000079DD
		public Delete(string providerName)
		{
			this.QueryCommandType = SqlQuery.QueryType.Delete;
			base.Provider = DataService.Providers[providerName];
			this.ProviderName = providerName;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:SubSonic.Delete" /> class.
		/// </summary>
		/// <param name="dataProvider">The data provider.</param>
		// Token: 0x06000197 RID: 407 RVA: 0x00009804 File Offset: 0x00007A04
		public Delete(DataProvider dataProvider)
		{
			this.QueryCommandType = SqlQuery.QueryType.Delete;
			base.Provider = dataProvider;
			this.ProviderName = dataProvider.Name;
		}
	}
}
