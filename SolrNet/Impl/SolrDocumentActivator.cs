using System;

namespace SolrNet.Impl
{
	// Token: 0x020000EC RID: 236
	public class SolrDocumentActivator<T> : ISolrDocumentActivator<T>
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x00011C18 File Offset: 0x0000FE18
		public T Create()
		{
			return Activator.CreateInstance<T>();
		}
	}
}
