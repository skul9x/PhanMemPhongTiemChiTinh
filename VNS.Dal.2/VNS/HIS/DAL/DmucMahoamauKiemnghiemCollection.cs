using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000066 RID: 102
	[Serializable]
	public class DmucMahoamauKiemnghiemCollection : ActiveList<DmucMahoamauKiemnghiem, DmucMahoamauKiemnghiemCollection>
	{
		// Token: 0x06000A15 RID: 2581 RVA: 0x000220D8 File Offset: 0x000202D8
		public DmucMahoamauKiemnghiemCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucMahoamauKiemnghiem dmucMahoamauKiemnghiem = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucMahoamauKiemnghiem.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucMahoamauKiemnghiem, null);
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
						base.Remove(dmucMahoamauKiemnghiem);
						break;
					}
				}
			}
			return this;
		}
	}
}
