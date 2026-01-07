using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000015 RID: 21
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public abstract class FieldDefinition : EngineObjectBase
	{
		// Token: 0x06000095 RID: 149 RVA: 0x000036FB File Offset: 0x000026FB
		internal FieldDefinition()
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003708 File Offset: 0x00002708
		protected virtual ISCRField RasField
		{
			get
			{
				return (ISCRField)base.RasObject;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003728 File Offset: 0x00002728
		public virtual string FormulaName
		{
			get
			{
				return this.RasField.FormulaForm;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003748 File Offset: 0x00002748
		public virtual FieldKind Kind
		{
			get
			{
				return FieldConverter.EROMFieldKindToDNETFieldKind(this.RasField.Kind);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000099 RID: 153 RVA: 0x0000376C File Offset: 0x0000276C
		public virtual string Name
		{
			get
			{
				return this.RasField.Name;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600009A RID: 154 RVA: 0x0000378C File Offset: 0x0000278C
		public virtual int NumberOfBytes
		{
			get
			{
				return this.RasField.Length;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000037AC File Offset: 0x000027AC
		[Obsolete]
		public virtual short UseCount
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000037C0 File Offset: 0x000027C0
		public virtual FieldValueType ValueType
		{
			get
			{
				return FieldConverter.EROMFieldValueTypeToDNETFieldValueType(this.RasField.Type);
			}
		}
	}
}
