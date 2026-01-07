using System;
using System.Collections;
using System.Collections.Specialized;

namespace Castle.Core
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class MethodMetaModelCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060001DF RID: 479 RVA: 0x000040E6 File Offset: 0x000030E6
		public void Add(MethodMetaModel model)
		{
			base.InnerList.Add(model);
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000040F5 File Offset: 0x000030F5
		public IDictionary MethodInfo2Model
		{
			get
			{
				if (this.methodInfo2Model == null)
				{
					this.methodInfo2Model = new HybridDictionary();
				}
				return this.methodInfo2Model;
			}
		}

		// Token: 0x0400006B RID: 107
		private IDictionary methodInfo2Model;
	}
}
