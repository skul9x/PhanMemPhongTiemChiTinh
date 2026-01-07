using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200000C RID: 12
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class Border : ReportObjectProperty
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002D14 File Offset: 0x00001D14
		protected override object RasProperty
		{
			get
			{
				return base.RasReportObject.Border;
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002D31 File Offset: 0x00001D31
		internal Border()
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002D3C File Offset: 0x00001D3C
		private ISCRBorder RasBorder
		{
			get
			{
				return (ISCRBorder)base.RasObject;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002D5C File Offset: 0x00001D5C
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002D80 File Offset: 0x00001D80
		public virtual Color BackgroundColor
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasBorder.BackgroundColor);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.BackgroundColor = (uint)ColorTranslator.ToOle(value);
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002DB8 File Offset: 0x00001DB8
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00002DDC File Offset: 0x00001DDC
		public virtual Color BorderColor
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasBorder.BorderColor);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.BorderColor = (uint)ColorTranslator.ToOle(value);
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002E14 File Offset: 0x00001E14
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00002E38 File Offset: 0x00001E38
		public virtual LineStyle BottomLineStyle
		{
			get
			{
				return FormatConverter.EROMLineStyleToDNETLineStyle(this.RasBorder.BottomLineStyle);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.BottomLineStyle = FormatConverter.DNETLineStyleToEROMLineStyle(value);
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002E70 File Offset: 0x00001E70
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00002E90 File Offset: 0x00001E90
		public virtual bool HasDropShadow
		{
			get
			{
				return this.RasBorder.HasDropShadow;
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.HasDropShadow = value;
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002EC0 File Offset: 0x00001EC0
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00002EE4 File Offset: 0x00001EE4
		public virtual LineStyle LeftLineStyle
		{
			get
			{
				return FormatConverter.EROMLineStyleToDNETLineStyle(this.RasBorder.LeftLineStyle);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.LeftLineStyle = FormatConverter.DNETLineStyleToEROMLineStyle(value);
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002F1C File Offset: 0x00001F1C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00002F40 File Offset: 0x00001F40
		public virtual LineStyle RightLineStyle
		{
			get
			{
				return FormatConverter.EROMLineStyleToDNETLineStyle(this.RasBorder.RightLineStyle);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.RightLineStyle = FormatConverter.DNETLineStyleToEROMLineStyle(value);
				this.Modify(iscrreportObject);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002F78 File Offset: 0x00001F78
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002F9C File Offset: 0x00001F9C
		public virtual LineStyle TopLineStyle
		{
			get
			{
				return FormatConverter.EROMLineStyleToDNETLineStyle(this.RasBorder.TopLineStyle);
			}
			set
			{
				ISCRReportObject iscrreportObject = base.RasReportObject.Clone(true);
				iscrreportObject.Border.TopLineStyle = FormatConverter.DNETLineStyleToEROMLineStyle(value);
				this.Modify(iscrreportObject);
			}
		}
	}
}
