using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000048 RID: 72
	public class RibbonLayoutCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x0003ADCC File Offset: 0x00038FCC
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0003ADCF File Offset: 0x00038FCF
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x0003ADD2 File Offset: 0x00038FD2
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒵᓊᓢᓘᓞᓝ");
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0003ADE0 File Offset: 0x00038FE0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒵᓊᓢᓘᓞᓝ") + num])
			{
				RibbonLayout ribbonLayout = new RibbonLayout();
				propertyValue.DeserializeObject(ribbonLayout);
				this.Add(ribbonLayout);
				num++;
			}
			foreach (object obj in this)
			{
				RibbonLayout ribbonLayout2 = (RibbonLayout)obj;
				if (ribbonLayout2.a)
				{
					this.Ribbon.CurrentLayout = ribbonLayout2;
				}
			}
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x0003AEA8 File Offset: 0x000390A8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				RibbonLayout value = (RibbonLayout)obj;
				info.AddValue(global::a.a("ᒵᓊᓢᓘᓞᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0003AF18 File Offset: 0x00039118
		internal RibbonLayoutCollection(Ribbon ribbon)
		{
			this.a = ribbon;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x0003AF27 File Offset: 0x00039127
		internal RibbonLayoutCollection(RibbonLayout parentLayout)
		{
			this.a = parentLayout;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0003AF36 File Offset: 0x00039136
		internal RibbonLayout a()
		{
			return this.a;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0003AF3E File Offset: 0x0003913E
		public Ribbon Ribbon
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0003AF46 File Offset: 0x00039146
		internal Ribbon a()
		{
			if (this.a == null)
			{
				return this.a;
			}
			return this.a.b();
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0003AF62 File Offset: 0x00039162
		public void Add(RibbonLayout layout)
		{
			base.List.Add(layout);
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x0003AF74 File Offset: 0x00039174
		public void AddRange(RibbonLayout[] layouts)
		{
			foreach (RibbonLayout layout in layouts)
			{
				this.Add(layout);
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0003AF9C File Offset: 0x0003919C
		protected override void OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (value.GetType() != typeof(RibbonLayout))
			{
				throw new InvalidCastException();
			}
			RibbonLayout ribbonLayout = (RibbonLayout)value;
			if (ribbonLayout.a() != null)
			{
				throw new InvalidOperationException();
			}
			if (this.a == null && !ribbonLayout.StandAlone)
			{
				throw new InvalidOperationException(global::a.a("ᒸᓗᓕᓢᒉᓜᓝᓊᓗᓍᓊᓕᓘᓗᓎᒉᓕᓊᓢᓘᓞᓝᓜᒉᓌᓊᓗᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓝᓘᒉᓝᓑᓎᒉᓛᓘᓘᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓘᓏᒉᓕᓊᓢᓘᓞᓝᓜᒗ"));
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x0003B000 File Offset: 0x00039200
		protected override void OnInsertComplete(int index, object value)
		{
			RibbonLayout ribbonLayout = (RibbonLayout)value;
			ribbonLayout.a(this);
			ribbonLayout.a();
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0003B021 File Offset: 0x00039221
		public void Remove(RibbonLayout layout)
		{
			base.List.Remove(layout);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0003B030 File Offset: 0x00039230
		protected override void OnRemoveComplete(int index, object value)
		{
			Ribbon ribbon = this.a();
			if (ribbon != null && ribbon.CurrentLayout == (RibbonLayout)value)
			{
				ribbon.CurrentLayout = null;
			}
			((RibbonLayout)value).a(null);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0003B068 File Offset: 0x00039268
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				RibbonLayout ribbonLayout = (RibbonLayout)obj;
				ribbonLayout.a(null);
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0003B0BC File Offset: 0x000392BC
		public int IndexOf(RibbonLayout layout)
		{
			return base.List.IndexOf(layout);
		}

		// Token: 0x170001AA RID: 426
		public RibbonLayout this[int index]
		{
			get
			{
				return (RibbonLayout)base.List[index];
			}
		}

		// Token: 0x170001AB RID: 427
		public RibbonLayout this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in this)
				{
					RibbonLayout ribbonLayout = (RibbonLayout)obj;
					if (string.Compare(ribbonLayout.Key, key, true, invariantCulture) == 0)
					{
						return ribbonLayout;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0003B154 File Offset: 0x00039354
		public bool Contains(RibbonLayout layout)
		{
			return base.List.Contains(layout);
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0003B164 File Offset: 0x00039364
		public bool Contains(string layoutKey)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				RibbonLayout ribbonLayout = (RibbonLayout)obj;
				if (string.Compare(ribbonLayout.Key, layoutKey, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0003B1D4 File Offset: 0x000393D4
		internal RibbonLayout b()
		{
			foreach (object obj in this)
			{
				RibbonLayout ribbonLayout = (RibbonLayout)obj;
				RibbonLayout ribbonLayout2 = ribbonLayout.b();
				if (ribbonLayout2 != null)
				{
					return ribbonLayout2;
				}
			}
			return null;
		}

		// Token: 0x040004FE RID: 1278
		private RibbonLayout a;

		// Token: 0x040004FF RID: 1279
		internal Ribbon a;
	}
}
