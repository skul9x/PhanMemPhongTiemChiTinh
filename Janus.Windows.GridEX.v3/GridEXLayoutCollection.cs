using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000117 RID: 279
	public class GridEXLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060018B8 RID: 6328 RVA: 0x00098C08 File Offset: 0x00096E08
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x00098C0B File Offset: 0x00096E0B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x00098C0E File Offset: 0x00096E0E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x00098C1C File Offset: 0x00096E1C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				GridEXLayout gridEXLayout = new GridEXLayout();
				propertyValue.DeserializeObject(gridEXLayout);
				this.Add(gridEXLayout);
				num++;
			}
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x00098C88 File Offset: 0x00096E88
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXLayout value = (GridEXLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x00098CF8 File Offset: 0x00096EF8
		internal GridEXLayoutCollection(GridEX gridEX)
		{
			this.a = gridEX;
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x00098D07 File Offset: 0x00096F07
		internal GridEXLayoutCollection(GridEXLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x00098D16 File Offset: 0x00096F16
		internal GridEXLayout a()
		{
			return this.a;
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x00098D1E File Offset: 0x00096F1E
		internal GridEX a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.a();
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x00098D3A File Offset: 0x00096F3A
		internal GridEX b()
		{
			return this.a;
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x00098D42 File Offset: 0x00096F42
		public void Add(GridEXLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x060018C3 RID: 6339 RVA: 0x00098D54 File Offset: 0x00096F54
		public void AddRange(GridEXLayout[] layouts)
		{
			foreach (GridEXLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x00098D7C File Offset: 0x00096F7C
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(GridEXLayout))
			{
				throw new InvalidCastException();
			}
			GridEXLayout gridEXLayout = (GridEXLayout)value;
			if (gridEXLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !gridEXLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x00098DE0 File Offset: 0x00096FE0
		protected override void OnInsertComplete(int index, object value)
		{
			GridEXLayout gridEXLayout = (GridEXLayout)value;
			gridEXLayout.a(this);
			gridEXLayout.a();
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x00098E01 File Offset: 0x00097001
		public void Remove(GridEXLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x00098E10 File Offset: 0x00097010
		protected override void OnRemoveComplete(int index, object value)
		{
			GridEX gridEX = this.a();
			if (gridEX != null && gridEX.CurrentLayout == (GridEXLayout)value)
			{
				gridEX.CurrentLayout = null;
			}
			((GridEXLayout)value).a(null);
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x00098E48 File Offset: 0x00097048
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				gridEXLayout.a(null);
			}
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x00098E9C File Offset: 0x0009709C
		public int IndexOf(GridEXLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x170004A2 RID: 1186
		public GridEXLayout this[int index]
		{
			get
			{
				return (GridEXLayout)base.List[index];
			}
		}

		// Token: 0x170004A3 RID: 1187
		public GridEXLayout this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXLayout gridEXLayout = (GridEXLayout)obj;
					if (string.Compare(gridEXLayout.Key, key, true) == 0)
					{
						return gridEXLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00098F28 File Offset: 0x00097128
		public bool Contains(GridEXLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x00098F38 File Offset: 0x00097138
		public bool Contains(string layoutKey)
		{
			foreach (object obj in this)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				if (string.Compare(gridEXLayout.Key, layoutKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060018CE RID: 6350 RVA: 0x00098F9C File Offset: 0x0009719C
		internal GridEXLayout b()
		{
			foreach (object obj in this)
			{
				GridEXLayout gridEXLayout = (GridEXLayout)obj;
				GridEXLayout gridEXLayout2 = gridEXLayout.b();
				if (gridEXLayout2 != null)
				{
					return gridEXLayout2;
				}
			}
			return null;
		}

		// Token: 0x04000992 RID: 2450
		private GridEXLayout a;

		// Token: 0x04000993 RID: 2451
		private GridEX a;
	}
}
