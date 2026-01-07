using System;
using System.ComponentModel;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000AC RID: 172
	public class GridEXCustomGroupCollection : JanusCustomGroupCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06001350 RID: 4944 RVA: 0x0007AF11 File Offset: 0x00079111
		internal GridEXCustomGroupCollection(GridEXTable owner) : base(owner)
		{
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0007AF1A File Offset: 0x0007911A
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				return this.owner as GridEXTable;
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x0007AF27 File Offset: 0x00079127
		public int Add(GridEXCustomGroup customGroup)
		{
			return base.BaseAdd(customGroup);
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x0007AF30 File Offset: 0x00079130
		public void Remove(GridEXCustomGroup customGroup)
		{
			base.BaseRemove(customGroup);
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x0007AF39 File Offset: 0x00079139
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0007AF42 File Offset: 0x00079142
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x0007AF4B File Offset: 0x0007914B
		public bool Contains(string key)
		{
			return base.BaseContains(key);
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x0007AF54 File Offset: 0x00079154
		public bool Contains(GridEXCustomGroup customGroup)
		{
			return base.BaseContains(customGroup);
		}

		// Token: 0x170003E5 RID: 997
		public GridEXCustomGroup this[int index]
		{
			get
			{
				return (GridEXCustomGroup)base.BaseGet(index);
			}
		}

		// Token: 0x170003E6 RID: 998
		public GridEXCustomGroup this[string key]
		{
			get
			{
				return (GridEXCustomGroup)base.BaseGet(key);
			}
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x0007AF79 File Offset: 0x00079179
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.a();
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x0007AF89 File Offset: 0x00079189
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.a();
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0007AF99 File Offset: 0x00079199
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0007AFA8 File Offset: 0x000791A8
		private void a()
		{
			GridEXTable gridEXTable = this.owner as GridEXTable;
			if (gridEXTable != null && gridEXTable.GridEX != null)
			{
				gridEXTable.GridEX.V();
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x0007AFD7 File Offset: 0x000791D7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x0007AFDA File Offset: 0x000791DA
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x0007AFDD File Offset: 0x000791DD
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0007AFEC File Offset: 0x000791EC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ") + num])
			{
				GridEXCustomGroup gridEXCustomGroup = new GridEXCustomGroup();
				gridEXCustomGroup.a = this.Table;
				propertyValue.DeserializeObject(gridEXCustomGroup);
				gridEXCustomGroup.a = null;
				base.BaseAdd(gridEXCustomGroup);
				num++;
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0007B064 File Offset: 0x00079264
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXCustomGroup value = (GridEXCustomGroup)obj;
				info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}
	}
}
