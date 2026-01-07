using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015E RID: 350
	[Serializable]
	public class MethaLuotdieutriCollection : ActiveList<MethaLuotdieutri, MethaLuotdieutriCollection>
	{
		// Token: 0x06002FC5 RID: 12229 RVA: 0x000B6CC8 File Offset: 0x000B4EC8
		public MethaLuotdieutriCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				MethaLuotdieutri methaLuotdieutri = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = methaLuotdieutri.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(methaLuotdieutri, null);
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
						base.Remove(methaLuotdieutri);
						break;
					}
				}
			}
			return this;
		}
	}
}
