using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class DmucKieudmucCollection : ActiveList<DmucKieudmuc, DmucKieudmucCollection>
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x00017C6C File Offset: 0x00015E6C
		public DmucKieudmucCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucKieudmuc dmucKieudmuc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucKieudmuc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucKieudmuc, null);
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
						base.Remove(dmucKieudmuc);
						break;
					}
				}
			}
			return this;
		}
	}
}
