using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200010A RID: 266
	public class GridEXFormatConditionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x000972F3 File Offset: 0x000954F3
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x000972F6 File Offset: 0x000954F6
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x000972F9 File Offset: 0x000954F9
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x00097308 File Offset: 0x00095508
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition();
				base.InnerList.Add(gridEXFormatCondition);
				gridEXFormatCondition.a(this);
				gridEXFormatCondition.a = num;
				num++;
				propertyValue.DeserializeObject(gridEXFormatCondition);
			}
			this.b();
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x00097388 File Offset: 0x00095588
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXFormatCondition value = (GridEXFormatCondition)obj;
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000973F8 File Offset: 0x000955F8
		internal GridEXFormatConditionCollection(GridEXTable table)
		{
			this.a = table;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x00097407 File Offset: 0x00095607
		internal GridEX a()
		{
			if (this.a != null)
			{
				return this.a.GridEX;
			}
			return null;
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x0009741E File Offset: 0x0009561E
		public int IndexOf(GridEXFormatCondition formatCondition)
		{
			return base.InnerList.IndexOf(formatCondition);
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x0009742C File Offset: 0x0009562C
		public void AddRange(GridEXFormatCondition[] conditions)
		{
			for (int i = 0; i < conditions.Length; i++)
			{
				if (conditions[i] != null)
				{
					base.InnerList.Add(conditions[i]);
					conditions[i].a = base.Count - 1;
					conditions[i].a(this);
				}
			}
			this.b();
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0009747C File Offset: 0x0009567C
		public void Add(GridEXFormatCondition condition)
		{
			if (condition == null)
			{
				throw new ArgumentNullException();
			}
			if (condition.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (!condition.a(this.a))
			{
				throw new ArgumentException();
			}
			base.InnerList.Add(condition);
			condition.a = base.Count - 1;
			condition.a(this);
			this.b();
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000974DC File Offset: 0x000956DC
		public new void RemoveAt(int index)
		{
			GridEXFormatCondition condition = this[index];
			this.Remove(condition);
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000974F8 File Offset: 0x000956F8
		public void Remove(GridEXFormatCondition condition)
		{
			if (condition == null)
			{
				throw new ArgumentNullException();
			}
			base.InnerList.Remove(condition);
			condition.a(null);
			this.a();
			this.b();
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x00097524 File Offset: 0x00095724
		private void a()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].a = i;
			}
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x00097550 File Offset: 0x00095750
		protected override void OnClear()
		{
			base.OnClear();
			foreach (object obj in this)
			{
				GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)obj;
				gridEXFormatCondition.a(null);
			}
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x000975AC File Offset: 0x000957AC
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.b();
		}

		// Token: 0x1700047C RID: 1148
		public GridEXFormatCondition this[int index]
		{
			get
			{
				return (GridEXFormatCondition)base.InnerList[index];
			}
		}

		// Token: 0x1700047D RID: 1149
		public GridEXFormatCondition this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXFormatCondition gridEXFormatCondition = (GridEXFormatCondition)obj;
					if (string.Compare(gridEXFormatCondition.Key, key, true) == 0)
					{
						return gridEXFormatCondition;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x00097638 File Offset: 0x00095838
		private void b()
		{
			this.c();
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x00097640 File Offset: 0x00095840
		internal void c()
		{
			if (this.a() != null)
			{
				this.a().p(this.a);
			}
		}

		// Token: 0x0400096B RID: 2411
		internal GridEXTable a;
	}
}
