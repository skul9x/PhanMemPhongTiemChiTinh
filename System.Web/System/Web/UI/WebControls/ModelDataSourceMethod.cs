using System;
using System.Collections.Specialized;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000369 RID: 873
	public class ModelDataSourceMethod
	{
		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06002855 RID: 10325 RVA: 0x000826D0 File Offset: 0x000808D0
		// (set) Token: 0x06002856 RID: 10326 RVA: 0x000826D8 File Offset: 0x000808D8
		public object Instance { get; internal set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06002857 RID: 10327 RVA: 0x000826E1 File Offset: 0x000808E1
		public OrderedDictionary Parameters
		{
			get
			{
				return this._parameters.Value;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x000826EE File Offset: 0x000808EE
		// (set) Token: 0x06002859 RID: 10329 RVA: 0x000826F6 File Offset: 0x000808F6
		public MethodInfo MethodInfo { get; private set; }

		// Token: 0x0600285A RID: 10330 RVA: 0x000826FF File Offset: 0x000808FF
		public ModelDataSourceMethod(object instance, MethodInfo methodInfo)
		{
			if (methodInfo == null)
			{
				throw new ArgumentNullException("methodInfo");
			}
			this.Instance = instance;
			this.MethodInfo = methodInfo;
		}

		// Token: 0x04001DED RID: 7661
		private Lazy<OrderedDictionary> _parameters = new Lazy<OrderedDictionary>();
	}
}
