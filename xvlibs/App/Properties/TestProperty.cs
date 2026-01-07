using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools.Annotations;

namespace App.Properties
{
	// Token: 0x0200005B RID: 91
	public class TestProperty
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0000ECF8 File Offset: 0x0000CEF8
		public TestProperty()
		{
			this.myAnnUnit = 11;
			this.myColor = Color.Red;
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000ED18 File Offset: 0x0000CF18
		// (set) Token: 0x0600039C RID: 924 RVA: 0x0000ED2F File Offset: 0x0000CF2F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Marker settings")]
		[DisplayName("AnnUnit")]
		[Description("AnnUnit.")]
		public AnnUnit myAnnUnit { get; set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000ED38 File Offset: 0x0000CF38
		// (set) Token: 0x0600039E RID: 926 RVA: 0x0000ED4F File Offset: 0x0000CF4F
		[XmlIgnore]
		[Browsable(true)]
		[Description("Color")]
		[DisplayName("Color")]
		[ReadOnly(false)]
		[Category("Marker settings")]
		public Color myColor { get; set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000ED58 File Offset: 0x0000CF58
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x0000ED78 File Offset: 0x0000CF78
		[Browsable(false)]
		[XmlElement("myColor")]
		public string _MyColor
		{
			get
			{
				return this.myColor.Name;
			}
			set
			{
				this.myColor = Color.FromName(value);
			}
		}
	}
}
