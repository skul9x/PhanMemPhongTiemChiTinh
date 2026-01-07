using System;
using Microsoft.Practices.ServiceLocation;

namespace SolrNet.Utils
{
	// Token: 0x02000143 RID: 323
	public interface IContainer : IServiceLocator, IServiceProvider
	{
		// Token: 0x0600071A RID: 1818
		void Register<T>(Converter<IContainer, T> factory);

		// Token: 0x0600071B RID: 1819
		void Register<T>(string key, Converter<IContainer, T> factory);

		// Token: 0x0600071C RID: 1820
		void Register(string key, Type serviceType, Converter<IContainer, object> factory);

		// Token: 0x0600071D RID: 1821
		void RemoveAll<T>();

		// Token: 0x0600071E RID: 1822
		void Remove<T>();

		// Token: 0x0600071F RID: 1823
		void Remove<T>(string key);

		// Token: 0x06000720 RID: 1824
		void Remove(string key, Type serviceType);
	}
}
