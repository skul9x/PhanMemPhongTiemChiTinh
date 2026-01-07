using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class DmucNhanvienCollection : ActiveList<DmucNhanvien, DmucNhanvienCollection>
	{
		// Token: 0x060007E1 RID: 2017 RVA: 0x0001B19C File Offset: 0x0001939C
		public DmucNhanvienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucNhanvien dmucNhanvien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucNhanvien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucNhanvien, null);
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
						base.Remove(dmucNhanvien);
						break;
					}
				}
			}
			return this;
		}
	}
}
