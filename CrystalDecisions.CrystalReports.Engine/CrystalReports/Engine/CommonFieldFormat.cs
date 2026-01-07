using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000010 RID: 16
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class CommonFieldFormat : ReportObjectProperty
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000339C File Offset: 0x0000239C
		protected override object RasProperty
		{
			get
			{
				return ((ISCRFieldObject)base.RasReportObject).FieldFormat.CommonFormat;
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000033C3 File Offset: 0x000023C3
		internal CommonFieldFormat()
		{
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000084 RID: 132 RVA: 0x000033D0 File Offset: 0x000023D0
		private ISCRCommonFieldFormat RasCommonFieldFormat
		{
			get
			{
				return (ISCRCommonFieldFormat)base.RasObject;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000033F0 File Offset: 0x000023F0
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00003410 File Offset: 0x00002410
		public virtual bool EnableSuppressIfDuplicated
		{
			get
			{
				return this.RasCommonFieldFormat.EnableSuppressIfDuplicated;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.CommonFormat.EnableSuppressIfDuplicated = value;
				this.Modify(iscrfieldObject);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000344C File Offset: 0x0000244C
		// (set) Token: 0x06000088 RID: 136 RVA: 0x0000346C File Offset: 0x0000246C
		public virtual bool EnableUseSystemDefaults
		{
			get
			{
				return this.RasCommonFieldFormat.EnableSystemDefault;
			}
			set
			{
				ISCRFieldObject iscrfieldObject = (ISCRFieldObject)base.RasReportObject.Clone(true);
				iscrfieldObject.FieldFormat.CommonFormat.EnableSystemDefault = value;
				this.Modify(iscrfieldObject);
			}
		}
	}
}
