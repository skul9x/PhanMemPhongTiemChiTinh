using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x02000058 RID: 88
	public abstract class SingleTypeQuerySerializer<T> : ISolrQuerySerializer
	{
		// Token: 0x0600018A RID: 394 RVA: 0x00005410 File Offset: 0x00003610
		public bool CanHandleType(Type t)
		{
			return t == typeof(T);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00005434 File Offset: 0x00003634
		public string Serialize(object q)
		{
			return this.Serialize((T)((object)q));
		}

		// Token: 0x0600018C RID: 396
		public abstract string Serialize(T q);
	}
}
