using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000166 RID: 358
	[Serializable]
	public class NghiomLogCollection : ActiveList<NghiomLog, NghiomLogCollection>
	{
		// Token: 0x060030E0 RID: 12512 RVA: 0x000BB018 File Offset: 0x000B9218
		public NghiomLogCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NghiomLog nghiomLog = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = nghiomLog.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(nghiomLog, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(nghiomLog);
						break;
					}
				}
			}
			return this;
		}
	}
}
