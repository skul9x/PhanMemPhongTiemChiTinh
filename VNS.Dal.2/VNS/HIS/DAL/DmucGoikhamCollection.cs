using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000046 RID: 70
	[Serializable]
	public class DmucGoikhamCollection : ActiveList<DmucGoikham, DmucGoikhamCollection>
	{
		// Token: 0x06000709 RID: 1801 RVA: 0x00018998 File Offset: 0x00016B98
		public DmucGoikhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucGoikham dmucGoikham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucGoikham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucGoikham, null);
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
						base.Remove(dmucGoikham);
						break;
					}
				}
			}
			return this;
		}
	}
}
