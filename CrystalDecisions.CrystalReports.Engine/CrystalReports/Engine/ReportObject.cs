using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000008 RID: 8
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class ReportObject : EngineObjectBase
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002899 File Offset: 0x00001899
		internal ReportObject()
		{
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000028A4 File Offset: 0x000018A4
		private ISCRReportObject RasReportObject
		{
			get
			{
				return (ISCRReportObject)base.RasObject;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000028C4 File Offset: 0x000018C4
		public virtual Border Border
		{
			get
			{
				Border border = (Border)base.EngineObjectFactory.GetEngineObject(typeof(Border), this.RasReportObject.Border);
				border.RasReportObject = this.RasReportObject;
				return border;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000290C File Offset: 0x0000190C
		// (set) Token: 0x06000042 RID: 66 RVA: 0x0000292C File Offset: 0x0000192C
		public virtual int Height
		{
			get
			{
				return this.RasReportObject.Height;
			}
			set
			{
				ISCRReportObject iscrreportObject = this.RasReportObject.Clone(true);
				iscrreportObject.Height = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasReportObject, iscrreportObject);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000043 RID: 67 RVA: 0x0000296C File Offset: 0x0000196C
		public ReportObjectKind Kind
		{
			get
			{
				return ObjectConverter.EROMReportObjectKindToDNETReportObjectKind(this.RasReportObject.Kind);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002990 File Offset: 0x00001990
		// (set) Token: 0x06000045 RID: 69 RVA: 0x000029B0 File Offset: 0x000019B0
		public virtual int Left
		{
			get
			{
				return this.RasReportObject.Left;
			}
			set
			{
				ISCRReportObject iscrreportObject = this.RasReportObject.Clone(true);
				iscrreportObject.Left = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasReportObject, iscrreportObject);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000029F0 File Offset: 0x000019F0
		public virtual string Name
		{
			get
			{
				return this.RasReportObject.Name;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002A10 File Offset: 0x00001A10
		public virtual ObjectFormat ObjectFormat
		{
			get
			{
				ObjectFormat objectFormat = (ObjectFormat)base.EngineObjectFactory.GetEngineObject(typeof(ObjectFormat), this.RasReportObject.Format);
				objectFormat.RasReportObject = this.RasReportObject;
				return objectFormat;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002A58 File Offset: 0x00001A58
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002A78 File Offset: 0x00001A78
		public virtual int Top
		{
			get
			{
				return this.RasReportObject.Top;
			}
			set
			{
				ISCRReportObject iscrreportObject = this.RasReportObject.Clone(true);
				iscrreportObject.Top = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasReportObject, iscrreportObject);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002AB8 File Offset: 0x00001AB8
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002AD8 File Offset: 0x00001AD8
		public virtual int Width
		{
			get
			{
				return this.RasReportObject.Width;
			}
			set
			{
				ISCRReportObject iscrreportObject = this.RasReportObject.Clone(true);
				iscrreportObject.Width = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasReportObject, iscrreportObject);
			}
		}
	}
}
