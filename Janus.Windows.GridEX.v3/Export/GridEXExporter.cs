using System;
using System.ComponentModel;
using System.IO;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000F5 RID: 245
	public class GridEXExporter : Component
	{
		// Token: 0x06001731 RID: 5937 RVA: 0x0008D2AE File Offset: 0x0008B4AE
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x0008D2CD File Offset: 0x0008B4CD
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x0008D2DA File Offset: 0x0008B4DA
		public GridEXExporter()
		{
			this.a();
			this.b();
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x0008D2F5 File Offset: 0x0008B4F5
		public GridEXExporter(IContainer container)
		{
			container.Add(this);
			this.a();
			this.b();
		}

		// Token: 0x06001735 RID: 5941 RVA: 0x0008D317 File Offset: 0x0008B517
		private void b()
		{
			this.a = true;
			this.b = false;
			this.c = true;
			this.d = true;
			this.a = ExportMode.AllRows;
			this.a = global::a.a("ᒼᓑᓎᓎᓝᒚ");
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x0008D34C File Offset: 0x0008B54C
		// (set) Token: 0x06001737 RID: 5943 RVA: 0x0008D354 File Offset: 0x0008B554
		[DefaultValue(null)]
		public GridEX GridEX
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x0008D35D File Offset: 0x0008B55D
		// (set) Token: 0x06001739 RID: 5945 RVA: 0x0008D365 File Offset: 0x0008B565
		[DefaultValue("Sheet1")]
		public string SheetName
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x0008D36E File Offset: 0x0008B56E
		// (set) Token: 0x0600173B RID: 5947 RVA: 0x0008D376 File Offset: 0x0008B576
		[DefaultValue(true)]
		public bool IncludeCollapsedRows
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x0600173C RID: 5948 RVA: 0x0008D37F File Offset: 0x0008B57F
		// (set) Token: 0x0600173D RID: 5949 RVA: 0x0008D387 File Offset: 0x0008B587
		[DefaultValue(false)]
		public bool IncludeChildTables
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x0600173E RID: 5950 RVA: 0x0008D390 File Offset: 0x0008B590
		// (set) Token: 0x0600173F RID: 5951 RVA: 0x0008D398 File Offset: 0x0008B598
		[DefaultValue(true)]
		public bool IncludeHeaders
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001740 RID: 5952 RVA: 0x0008D3A1 File Offset: 0x0008B5A1
		// (set) Token: 0x06001741 RID: 5953 RVA: 0x0008D3A9 File Offset: 0x0008B5A9
		[DefaultValue(true)]
		public bool IncludeFormatStyle
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0008D3B2 File Offset: 0x0008B5B2
		public void Export(Stream stream)
		{
			if (this.a != null && this.a.RootTable != null)
			{
				if (!this.a.IsHandleCreated)
				{
					this.a.CreateControl();
				}
				this.a(stream);
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001743 RID: 5955 RVA: 0x0008D3E8 File Offset: 0x0008B5E8
		// (set) Token: 0x06001744 RID: 5956 RVA: 0x0008D3F0 File Offset: 0x0008B5F0
		[Description("Determines which rows are included in the document created by the GridEXExporter.")]
		[DefaultValue(ExportMode.AllRows)]
		public ExportMode ExportMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ExportMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				this.a = value;
			}
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0008D418 File Offset: 0x0008B618
		private void a(Stream A_1)
		{
			JNSCU jnscu = new JNSCU();
			jnscu.a(A_1, this, this.a.GetRows());
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x0008D43E File Offset: 0x0008B63E
		// (set) Token: 0x06001747 RID: 5959 RVA: 0x0008D446 File Offset: 0x0008B646
		[DefaultValue(true)]
		public bool IncludeExcelProcessingInstruction
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x040008C1 RID: 2241
		private IContainer a;

		// Token: 0x040008C2 RID: 2242
		private GridEX a;

		// Token: 0x040008C3 RID: 2243
		private bool a;

		// Token: 0x040008C4 RID: 2244
		private bool b;

		// Token: 0x040008C5 RID: 2245
		private bool c;

		// Token: 0x040008C6 RID: 2246
		private bool d;

		// Token: 0x040008C7 RID: 2247
		private ExportMode a;

		// Token: 0x040008C8 RID: 2248
		private string a;

		// Token: 0x040008C9 RID: 2249
		private bool e = true;
	}
}
