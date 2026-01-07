using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class DmucNhanvienCollection : ActiveList<DmucNhanvien, DmucNhanvienCollection>
	{
		// Token: 0x06000A60 RID: 2656 RVA: 0x00022C2C File Offset: 0x00020E2C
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
