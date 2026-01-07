using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools.MedicalViewer;

namespace App.Properties
{
	// Token: 0x02000058 RID: 88
	public class MagnifyProperty
	{
		// Token: 0x06000347 RID: 839 RVA: 0x0000E4FC File Offset: 0x0000C6FC
		public MagnifyProperty()
		{
			this.Width = 250;
			this.Height = 250;
			this.Zoom = 200;
			this.BorderSize = 1;
			this.Border3D = false;
			this.Crosshair = 0;
			this.Elliptical = false;
			this.PenColor = Color.Red;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000E564 File Offset: 0x0000C764
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000E57B File Offset: 0x0000C77B
		[DisplayName("Width")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Magnify settings")]
		[Description("Width")]
		public int Width { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000E584 File Offset: 0x0000C784
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000E59B File Offset: 0x0000C79B
		[Browsable(true)]
		[DisplayName("Height")]
		[ReadOnly(false)]
		[Category("Magnify settings")]
		[Description("Height")]
		public int Height { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000E5A4 File Offset: 0x0000C7A4
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000E5BB File Offset: 0x0000C7BB
		[Browsable(true)]
		[Category("Magnify settings")]
		[Description("Zoom. example--> 200=200%")]
		[DisplayName("Zoom")]
		[ReadOnly(false)]
		public int Zoom { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000E5DB File Offset: 0x0000C7DB
		[DisplayName("Border Size")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Magnify settings")]
		[Description("Border Size")]
		public int BorderSize { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000E5E4 File Offset: 0x0000C7E4
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000E5FB File Offset: 0x0000C7FB
		[Category("Magnify settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Border3D")]
		[DisplayName("Border3D")]
		public bool Border3D { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000E604 File Offset: 0x0000C804
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000E61B File Offset: 0x0000C81B
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("Crosshair")]
		[Category("Magnify settings")]
		[Description("Crosshair")]
		public MedicalViewerCrosshairStyle Crosshair { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000E624 File Offset: 0x0000C824
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0000E63B File Offset: 0x0000C83B
		[Browsable(true)]
		[DisplayName("Elliptical")]
		[ReadOnly(false)]
		[Category("Magnify settings")]
		[Description("Elippse frame")]
		public bool Elliptical { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000E644 File Offset: 0x0000C844
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000E65B File Offset: 0x0000C85B
		[Browsable(true)]
		[Category("Magnify settings")]
		[DisplayName("PenColor")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Description("PenColor")]
		public Color PenColor { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000E664 File Offset: 0x0000C864
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000E684 File Offset: 0x0000C884
		[XmlElement("Color")]
		[Browsable(false)]
		public string _MyColor
		{
			get
			{
				return this.PenColor.Name;
			}
			set
			{
				this.PenColor = Color.FromName(value);
			}
		}
	}
}
