using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000080 RID: 128
	public class StatusBarPanel : ButtonCommand
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x0004FD5E File Offset: 0x0004DF5E
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = PanelBehavior.Button;
			this.a = 100;
			this.a = HorizontalAlignment.Left;
			this.b = HorizontalAlignment.Left;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x0004FD83 File Offset: 0x0004DF83
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.StatusBarPanel;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0004FD87 File Offset: 0x0004DF87
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0004FD8F File Offset: 0x0004DF8F
		[Description("Specifies the appearance and behavior of the StatusBarPanel")]
		[DefaultValue(PanelBehavior.Button)]
		public PanelBehavior PanelBehavior
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒹᓊᓗᓎᓕᒫᓎᓑᓊᓋᓒᓘᓛ"));
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0004FDB1 File Offset: 0x0004DFB1
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x0004FDB9 File Offset: 0x0004DFB9
		[DefaultValue(StatusBarPanelAutoSize.None)]
		[Localizable(false)]
		[Description("Indicates whether the status bar panel is autosized.")]
		public StatusBarPanelAutoSize AutoSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒪᓞᓝᓘᒼᓒᓣᓎ"));
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0004FDDB File Offset: 0x0004DFDB
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x0004FDE3 File Offset: 0x0004DFE3
		[Localizable(true)]
		[Description("Represents the width of the status bar panel whithin the UIStatusBar control.")]
		[DefaultValue(100)]
		public int Width
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᓀᓒᓍᓝᓑ"));
				}
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0004FE05 File Offset: 0x0004E005
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x0004FE0D File Offset: 0x0004E00D
		[DefaultValue(HorizontalAlignment.Left)]
		[Description("Determines the horizontal alignment of the text.")]
		public HorizontalAlignment TextAlignment
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒽᓎᓡᓝᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0004FE2F File Offset: 0x0004E02F
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x0004FE37 File Offset: 0x0004E037
		[DefaultValue(HorizontalAlignment.Left)]
		[Description("Determines the horizontal alignment of the image.")]
		public HorizontalAlignment ImageAlignment
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒪᓕᓒᓐᓗᓖᓎᓗᓝ"));
				}
			}
		}

		// Token: 0x0400063E RID: 1598
		private new HorizontalAlignment a;

		// Token: 0x0400063F RID: 1599
		private new HorizontalAlignment b;

		// Token: 0x04000640 RID: 1600
		private new StatusBarPanelAutoSize a = StatusBarPanelAutoSize.None;

		// Token: 0x04000641 RID: 1601
		internal new int a = 100;

		// Token: 0x04000642 RID: 1602
		private new PanelBehavior a;
	}
}
