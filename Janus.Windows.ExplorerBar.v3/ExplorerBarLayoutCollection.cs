using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000009 RID: 9
	public class ExplorerBarLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000F188 File Offset: 0x0000D388
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000F18B File Offset: 0x0000D38B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000F18E File Offset: 0x0000D38E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000F19C File Offset: 0x0000D39C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				ExplorerBarLayout explorerBarLayout = new ExplorerBarLayout();
				propertyValue.DeserializeObject(explorerBarLayout);
				this.Add(explorerBarLayout);
				num++;
			}
			foreach (object obj in this)
			{
				ExplorerBarLayout explorerBarLayout2 = (ExplorerBarLayout)obj;
				if (explorerBarLayout2.a)
				{
					this.b().CurrentLayout = explorerBarLayout2;
				}
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000F264 File Offset: 0x0000D464
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ExplorerBarLayout value = (ExplorerBarLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
		internal ExplorerBarLayoutCollection(ExplorerBar expBar)
		{
			this.a = expBar;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000F2E3 File Offset: 0x0000D4E3
		internal ExplorerBarLayoutCollection(ExplorerBarLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000F2F2 File Offset: 0x0000D4F2
		internal ExplorerBarLayout a()
		{
			return this.a;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000F2FA File Offset: 0x0000D4FA
		internal ExplorerBar a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.a();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000F316 File Offset: 0x0000D516
		internal ExplorerBar b()
		{
			return this.a;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000F31E File Offset: 0x0000D51E
		public void Add(ExplorerBarLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000F330 File Offset: 0x0000D530
		public void AddRange(ExplorerBarLayout[] layouts)
		{
			foreach (ExplorerBarLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000F358 File Offset: 0x0000D558
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(ExplorerBarLayout))
			{
				throw new ArgumentException();
			}
			ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)value;
			if (explorerBarLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !explorerBarLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000F3BC File Offset: 0x0000D5BC
		internal ExplorerBarLayout b()
		{
			foreach (object obj in this)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				ExplorerBarLayout explorerBarLayout2 = explorerBarLayout.b();
				if (explorerBarLayout2 != null)
				{
					return explorerBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000F420 File Offset: 0x0000D620
		protected override void OnInsertComplete(int index, object value)
		{
			((ExplorerBarLayout)value).a(this);
			((ExplorerBarLayout)value).a();
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000F439 File Offset: 0x0000D639
		public void Remove(ExplorerBarLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000F448 File Offset: 0x0000D648
		protected override void OnRemoveComplete(int index, object value)
		{
			ExplorerBar explorerBar = this.a();
			if (explorerBar != null && explorerBar.CurrentLayout == (ExplorerBarLayout)value)
			{
				explorerBar.CurrentLayout = null;
			}
			((ExplorerBarLayout)value).a(null);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000F480 File Offset: 0x0000D680
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				explorerBarLayout.a(null);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000F4D4 File Offset: 0x0000D6D4
		public int IndexOf(ExplorerBarLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x1700004D RID: 77
		public ExplorerBarLayout this[int index]
		{
			get
			{
				return (ExplorerBarLayout)base.List[index];
			}
		}

		// Token: 0x1700004E RID: 78
		public ExplorerBarLayout this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
					if (string.Compare(explorerBarLayout.Key, key, true) == 0)
					{
						return explorerBarLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000F560 File Offset: 0x0000D760
		public bool Contains(ExplorerBarLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000F570 File Offset: 0x0000D770
		public bool Contains(string layoutKey)
		{
			foreach (object obj in this)
			{
				ExplorerBarLayout explorerBarLayout = (ExplorerBarLayout)obj;
				if (string.Compare(explorerBarLayout.Key, layoutKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040000B2 RID: 178
		private ExplorerBarLayout a;

		// Token: 0x040000B3 RID: 179
		private ExplorerBar a;
	}
}
