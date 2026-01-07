using System;
using System.Collections;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x0200012B RID: 299
	internal class JNSAS : IJanusXmlLayoutsSupport
	{
		// Token: 0x06001C7C RID: 7292 RVA: 0x000B55A8 File Offset: 0x000B37A8
		public JNSAS(ArrayList bars, UICommandManager manager)
		{
			this.a = bars;
			this.a = manager;
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000B55BE File Offset: 0x000B37BE
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000B55C1 File Offset: 0x000B37C1
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000B55C4 File Offset: 0x000B37C4
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000B55C8 File Offset: 0x000B37C8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			for (int i = 0; i < reader.Count; i++)
			{
				PropertyValue propertyValue = reader[i];
				UICommandBar uicommandBar = this.a.CommandBars.a(propertyValue.Name);
				if (uicommandBar != null)
				{
					JNSCF targetInstance = new JNSCF(uicommandBar);
					propertyValue.DeserializeObject(targetInstance);
				}
			}
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x000B5618 File Offset: 0x000B3818
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			foreach (object obj in this.a)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				JNSCF value = new JNSCF(uicommandBar);
				info.AddValue(uicommandBar.Key, value);
			}
		}

		// Token: 0x04000BED RID: 3053
		private UICommandManager a;

		// Token: 0x04000BEE RID: 3054
		private ArrayList a;
	}
}
