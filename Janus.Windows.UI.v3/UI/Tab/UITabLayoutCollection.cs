using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x020000A6 RID: 166
	public class UITabLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0006EA64 File Offset: 0x0006CC64
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0006EA67 File Offset: 0x0006CC67
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0006EA6A File Offset: 0x0006CC6A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0006EA78 File Offset: 0x0006CC78
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				UITabLayout uitabLayout = new UITabLayout();
				propertyValue.DeserializeObject(uitabLayout);
				this.Add(uitabLayout);
				num++;
			}
			foreach (object obj in this)
			{
				UITabLayout uitabLayout2 = (UITabLayout)obj;
				if (uitabLayout2.a && this.TabControl != null)
				{
					this.TabControl.CurrentLayout = uitabLayout2;
				}
			}
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x0006EB48 File Offset: 0x0006CD48
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UITabLayout value = (UITabLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0006EBB8 File Offset: 0x0006CDB8
		internal UITabLayoutCollection(UITab tabControl)
		{
			this.a = tabControl;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0006EBC7 File Offset: 0x0006CDC7
		internal UITabLayoutCollection(UITabLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0006EBD6 File Offset: 0x0006CDD6
		internal UITabLayout a()
		{
			return this.a;
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0006EBDE File Offset: 0x0006CDDE
		public UITab TabControl
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0006EBE6 File Offset: 0x0006CDE6
		internal UITab a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.b();
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x0006EC02 File Offset: 0x0006CE02
		public void Add(UITabLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0006EC14 File Offset: 0x0006CE14
		public void AddRange(UITabLayout[] layouts)
		{
			foreach (UITabLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x0006EC3C File Offset: 0x0006CE3C
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(UITabLayout))
			{
				throw new InvalidCastException();
			}
			UITabLayout uitabLayout = (UITabLayout)value;
			if (uitabLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !uitabLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x0006ECA0 File Offset: 0x0006CEA0
		protected override void OnInsertComplete(int index, object value)
		{
			UITabLayout uitabLayout = (UITabLayout)value;
			uitabLayout.a(this);
			uitabLayout.a();
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x0006ECC1 File Offset: 0x0006CEC1
		public void Remove(UITabLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x0006ECD0 File Offset: 0x0006CED0
		protected override void OnRemoveComplete(int index, object value)
		{
			UITab uitab = this.a();
			if (uitab != null && uitab.CurrentLayout == (UITabLayout)value)
			{
				uitab.CurrentLayout = null;
			}
			((UITabLayout)value).a(null);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0006ED08 File Offset: 0x0006CF08
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				UITabLayout uitabLayout = (UITabLayout)obj;
				uitabLayout.a(null);
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0006ED5C File Offset: 0x0006CF5C
		public int IndexOf(UITabLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x1700030E RID: 782
		public UITabLayout this[int index]
		{
			get
			{
				return (UITabLayout)base.List[index];
			}
		}

		// Token: 0x1700030F RID: 783
		public UITabLayout this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in this)
				{
					UITabLayout uitabLayout = (UITabLayout)obj;
					if (string.Compare(uitabLayout.Key, key, true, invariantCulture) == 0)
					{
						return uitabLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x0006EDF4 File Offset: 0x0006CFF4
		public bool Contains(UITabLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x0006EE04 File Offset: 0x0006D004
		public bool Contains(string layoutKey)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UITabLayout uitabLayout = (UITabLayout)obj;
				if (string.Compare(uitabLayout.Key, layoutKey, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x0006EE74 File Offset: 0x0006D074
		internal UITabLayout b()
		{
			foreach (object obj in this)
			{
				UITabLayout uitabLayout = (UITabLayout)obj;
				UITabLayout uitabLayout2 = uitabLayout.b();
				if (uitabLayout2 != null)
				{
					return uitabLayout2;
				}
			}
			return null;
		}

		// Token: 0x0400071C RID: 1820
		private UITabLayout a;

		// Token: 0x0400071D RID: 1821
		private UITab a;
	}
}
