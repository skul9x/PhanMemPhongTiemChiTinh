using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class DmucPhikemtheoCollection : ActiveList<DmucPhikemtheo, DmucPhikemtheoCollection>
	{
		// Token: 0x0600094F RID: 2383 RVA: 0x0001F52C File Offset: 0x0001D72C
		public DmucPhikemtheoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucPhikemtheo dmucPhikemtheo = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucPhikemtheo.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucPhikemtheo, null);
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
						base.Remove(dmucPhikemtheo);
						break;
					}
				}
			}
			return this;
		}
	}
}
