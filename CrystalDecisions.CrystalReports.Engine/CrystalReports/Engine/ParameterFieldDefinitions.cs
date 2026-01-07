using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000042 RID: 66
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class ParameterFieldDefinitions : FieldDefinitions, ICollection, IEnumerable, IEnumerator
	{
		// Token: 0x060001FB RID: 507 RVA: 0x00008D30 File Offset: 0x00007D30
		protected override object GetElementEngineObject(object rasObject)
		{
			if (rasObject is ISCRParameterField)
			{
				return (ParameterFieldDefinition)base.EngineObjectFactory.GetEngineObject(typeof(ParameterFieldDefinition), (ISCRParameterField)rasObject);
			}
			throw new ArgumentException();
		}

		// Token: 0x170000E9 RID: 233
		public virtual ParameterFieldDefinition this[string fieldName, string subreportName]
		{
			get
			{
				ISCRFields rasFields = this.RasFields;
				for (int i = 0; i < rasFields.Count; i++)
				{
					ISCRParameterField iscrparameterField = (ISCRParameterField)rasFields[i];
					if (string.Compare(iscrparameterField.ReportName, subreportName, true) == 0 && string.Compare(iscrparameterField.Name, fieldName, true) == 0)
					{
						return (ParameterFieldDefinition)this.GetElementEngineObject(iscrparameterField);
					}
				}
				int[] array = new int[1];
				int num = 0;
				array[num] = array[num - 1];
				return null;
			}
		}

		// Token: 0x170000EA RID: 234
		public virtual ParameterFieldDefinition this[string fieldName]
		{
			get
			{
				return this[this.RasFields.Find(fieldName, 0, 1024)];
			}
		}

		// Token: 0x170000EB RID: 235
		public virtual ParameterFieldDefinition this[int index]
		{
			get
			{
				return (ParameterFieldDefinition)this.GetElementEngineObject(this.RasFields[index]);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00008E65 File Offset: 0x00007E65
		internal ParameterFieldDefinitions()
		{
		}
	}
}
