using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class DmucHoatchatCollection : ActiveList<DmucHoatchat, DmucHoatchatCollection>
	{
		// Token: 0x060007CF RID: 1999 RVA: 0x0001B068 File Offset: 0x00019268
		public DmucHoatchatCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucHoatchat dmucHoatchat = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucHoatchat.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucHoatchat, null);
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
						base.Remove(dmucHoatchat);
						break;
					}
				}
			}
			return this;
		}
	}
}
