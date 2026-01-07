using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000007 RID: 7
	public class ButtonBarLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0001123C File Offset: 0x0000F43C
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0001123F File Offset: 0x0000F43F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00011244 File Offset: 0x0000F444
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				ButtonBarLayout buttonBarLayout = new ButtonBarLayout();
				propertyValue.DeserializeObject(buttonBarLayout);
				this.Add(buttonBarLayout);
				num++;
			}
			foreach (object obj in this)
			{
				ButtonBarLayout buttonBarLayout2 = (ButtonBarLayout)obj;
				if (buttonBarLayout2.a)
				{
					this.b().CurrentLayout = buttonBarLayout2;
				}
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001130C File Offset: 0x0000F50C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ButtonBarLayout value = (ButtonBarLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0001137C File Offset: 0x0000F57C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00011388 File Offset: 0x0000F588
		internal ButtonBarLayoutCollection(ButtonBar btnBar)
		{
			this.a = btnBar;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00011397 File Offset: 0x0000F597
		internal ButtonBarLayoutCollection(ButtonBarLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000113A6 File Offset: 0x0000F5A6
		internal ButtonBarLayout a()
		{
			return this.a;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x000113AE File Offset: 0x0000F5AE
		internal ButtonBar a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.a();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000113CA File Offset: 0x0000F5CA
		internal ButtonBar b()
		{
			return this.a;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000113D2 File Offset: 0x0000F5D2
		public void Add(ButtonBarLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000113E4 File Offset: 0x0000F5E4
		public void AddRange(ButtonBarLayout[] layouts)
		{
			foreach (ButtonBarLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0001140C File Offset: 0x0000F60C
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(ButtonBarLayout))
			{
				throw new ArgumentException();
			}
			ButtonBarLayout buttonBarLayout = (ButtonBarLayout)value;
			if (buttonBarLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !buttonBarLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0001146F File Offset: 0x0000F66F
		protected override void OnInsertComplete(int index, object value)
		{
			((ButtonBarLayout)value).a(this);
			((ButtonBarLayout)value).a();
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00011488 File Offset: 0x0000F688
		public void Remove(ButtonBarLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00011498 File Offset: 0x0000F698
		protected override void OnRemoveComplete(int index, object value)
		{
			ButtonBar buttonBar = this.a();
			if (buttonBar != null && buttonBar.CurrentLayout == (ButtonBarLayout)value)
			{
				buttonBar.CurrentLayout = null;
			}
			((ButtonBarLayout)value).a(null);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000114D0 File Offset: 0x0000F6D0
		internal ButtonBarLayout b()
		{
			foreach (object obj in this)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				ButtonBarLayout buttonBarLayout2 = buttonBarLayout.b();
				if (buttonBarLayout2 != null)
				{
					return buttonBarLayout2;
				}
			}
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00011534 File Offset: 0x0000F734
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				buttonBarLayout.a(null);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00011588 File Offset: 0x0000F788
		public int IndexOf(ButtonBarLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x17000053 RID: 83
		public ButtonBarLayout this[int index]
		{
			get
			{
				return (ButtonBarLayout)base.List[index];
			}
		}

		// Token: 0x17000054 RID: 84
		public ButtonBarLayout this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
					if (string.Compare(buttonBarLayout.Key, key, true) == 0)
					{
						return buttonBarLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00011614 File Offset: 0x0000F814
		public bool Contains(ButtonBarLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00011624 File Offset: 0x0000F824
		public bool Contains(string layoutKey)
		{
			foreach (object obj in this)
			{
				ButtonBarLayout buttonBarLayout = (ButtonBarLayout)obj;
				if (string.Compare(buttonBarLayout.Key, layoutKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040000A0 RID: 160
		private ButtonBarLayout a;

		// Token: 0x040000A1 RID: 161
		private ButtonBar a;
	}
}
