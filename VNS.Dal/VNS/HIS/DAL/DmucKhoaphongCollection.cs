using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000042 RID: 66
	[Serializable]
	public class DmucKhoaphongCollection : ActiveList<DmucKhoaphong, DmucKhoaphongCollection>
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x000161FC File Offset: 0x000143FC
		public DmucKhoaphongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucKhoaphong dmucKhoaphong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucKhoaphong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucKhoaphong, null);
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
						base.Remove(dmucKhoaphong);
						break;
					}
				}
			}
			return this;
		}
	}
}
