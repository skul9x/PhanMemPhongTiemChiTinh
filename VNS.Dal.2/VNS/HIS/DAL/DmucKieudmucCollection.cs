using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000056 RID: 86
	[Serializable]
	public class DmucKieudmucCollection : ActiveList<DmucKieudmuc, DmucKieudmucCollection>
	{
		// Token: 0x060008A7 RID: 2215 RVA: 0x0001DD44 File Offset: 0x0001BF44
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
