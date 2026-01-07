using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200004B RID: 75
	public class UIPanelLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00050698 File Offset: 0x0004E898
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x0005069B File Offset: 0x0004E89B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0005069E File Offset: 0x0004E89E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x000506AC File Offset: 0x0004E8AC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				UIPanelLayout uipanelLayout = new UIPanelLayout();
				propertyValue.DeserializeObject(uipanelLayout);
				this.Add(uipanelLayout);
				num++;
			}
			foreach (object obj in this)
			{
				UIPanelLayout uipanelLayout2 = (UIPanelLayout)obj;
				if (uipanelLayout2.a && this.PanelManager != null)
				{
					this.PanelManager.CurrentLayout = uipanelLayout2;
				}
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0005077C File Offset: 0x0004E97C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UIPanelLayout value = (UIPanelLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x000507EC File Offset: 0x0004E9EC
		internal UIPanelLayoutCollection(UIPanelManager manager)
		{
			this.a = manager;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x000507FB File Offset: 0x0004E9FB
		internal UIPanelLayoutCollection(UIPanelLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0005080A File Offset: 0x0004EA0A
		internal UIPanelLayout a()
		{
			return this.a;
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000E20 RID: 3616 RVA: 0x00050812 File Offset: 0x0004EA12
		public UIPanelManager PanelManager
		{
			get
			{
				if (this.a == null)
				{
					return this.a;
				}
				return this.a.a();
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0005082E File Offset: 0x0004EA2E
		public void Add(UIPanelLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00050840 File Offset: 0x0004EA40
		public void AddRange(UIPanelLayout[] layouts)
		{
			foreach (UIPanelLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x00050868 File Offset: 0x0004EA68
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(UIPanelLayout))
			{
				throw new InvalidCastException();
			}
			UIPanelLayout uipanelLayout = (UIPanelLayout)value;
			if (uipanelLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !uipanelLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000508CC File Offset: 0x0004EACC
		protected override void OnInsertComplete(int index, object value)
		{
			UIPanelLayout uipanelLayout = (UIPanelLayout)value;
			uipanelLayout.a(this);
			uipanelLayout.a();
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x000508ED File Offset: 0x0004EAED
		public void Remove(UIPanelLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000508FC File Offset: 0x0004EAFC
		protected override void OnRemoveComplete(int index, object value)
		{
			UIPanelManager panelManager = this.PanelManager;
			if (panelManager != null && panelManager.CurrentLayout == (UIPanelLayout)value)
			{
				panelManager.CurrentLayout = null;
			}
			((UIPanelLayout)value).a(null);
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00050934 File Offset: 0x0004EB34
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
				uipanelLayout.a(null);
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00050988 File Offset: 0x0004EB88
		public int IndexOf(UIPanelLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x17000259 RID: 601
		public UIPanelLayout this[int index]
		{
			get
			{
				return (UIPanelLayout)base.List[index];
			}
		}

		// Token: 0x1700025A RID: 602
		public UIPanelLayout this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in this)
				{
					UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
					if (string.Compare(uipanelLayout.Key, key, true, invariantCulture) == 0)
					{
						return uipanelLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00050A20 File Offset: 0x0004EC20
		public bool Contains(UIPanelLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00050A30 File Offset: 0x0004EC30
		public bool Contains(string layoutKey)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
				if (string.Compare(uipanelLayout.Key, layoutKey, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00050AA0 File Offset: 0x0004ECA0
		internal UIPanelLayout b()
		{
			foreach (object obj in this)
			{
				UIPanelLayout uipanelLayout = (UIPanelLayout)obj;
				UIPanelLayout uipanelLayout2 = uipanelLayout.b();
				if (uipanelLayout2 != null)
				{
					return uipanelLayout2;
				}
			}
			return null;
		}

		// Token: 0x04000505 RID: 1285
		private UIPanelLayout a;

		// Token: 0x04000506 RID: 1286
		private UIPanelManager a;
	}
}
