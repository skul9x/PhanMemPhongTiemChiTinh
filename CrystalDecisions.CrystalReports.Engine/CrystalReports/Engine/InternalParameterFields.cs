using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000065 RID: 101
	internal class InternalParameterFields : CollectionBase, IParameters, IList, ICollection, IEnumerable
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0001185C File Offset: 0x0001085C
		public InternalParameterFields(ParameterFieldDefinitions parameterFields)
		{
			foreach (object obj in parameterFields)
			{
				ParameterFieldDefinition field = (ParameterFieldDefinition)obj;
				base.InnerList.Add(new ParameterField(new InternalParameterField(field)));
			}
		}

		// Token: 0x170001AC RID: 428
		public virtual ParameterField this[string name, string subreportName]
		{
			get
			{
				int num = this.FindIndexOf(name, subreportName);
				ParameterField result;
				if (num < 0)
				{
					result = null;
				}
				else
				{
					result = this[num];
				}
				return result;
			}
		}

		// Token: 0x170001AD RID: 429
		public virtual ParameterField this[string name]
		{
			get
			{
				return this[name, string.Empty];
			}
		}

		// Token: 0x170001AE RID: 430
		public virtual ParameterField this[int index]
		{
			get
			{
				return (ParameterField)base.InnerList[index];
			}
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00011950 File Offset: 0x00010950
		public virtual ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType, string reportName)
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00011970 File Offset: 0x00010970
		public virtual ParameterField Add(string name, ParameterValueKind valueType, DiscreteOrRangeKind promptingType)
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00011990 File Offset: 0x00010990
		public virtual int Add(ParameterField parameterField)
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x000119B0 File Offset: 0x000109B0
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is InternalParameterFields)
			{
				InternalParameterFields internalParameterFields = (InternalParameterFields)obj;
				if (base.Count != internalParameterFields.Count)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < base.Count; i++)
					{
						if (!object.Equals(this[i], internalParameterFields[i]))
						{
							return false;
						}
					}
					result = true;
				}
			}
			else if (obj is ParameterFields)
			{
				ParameterFields parameterFields = (ParameterFields)obj;
				if (base.Count != parameterFields.Count)
				{
					result = false;
				}
				else
				{
					for (int i = 0; i < base.Count; i++)
					{
						if (!object.Equals(this[i], parameterFields[i]))
						{
							return false;
						}
					}
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00011AA8 File Offset: 0x00010AA8
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00011AC0 File Offset: 0x00010AC0
		private int FindIndexOf(string name, string reportName)
		{
			string strA = (name == null) ? string.Empty : name;
			string strA2 = (reportName == null) ? string.Empty : reportName;
			for (int i = 0; i < base.InnerList.Count; i++)
			{
				ParameterField parameterField = (ParameterField)base.InnerList[i];
				string strB = (parameterField.ReportName == null) ? string.Empty : parameterField.ReportName;
				if (string.Compare(strA, parameterField.ParameterFieldName, true) == 0 && string.Compare(strA2, strB, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00011B61 File Offset: 0x00010B61
		void IList.Remove(object value)
		{
			throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED"));
		}
	}
}
